using System;
using System.IO;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Widget;
using TechEmpire;
#if PLAY_GAMES
using Android.Gms.Games;
using Android.Gms.Games.Snapshot;
using Android.Runtime;
[assembly:MetaData("com.google.android.gms.games.APP_ID",Value="@string/mergeit_games_id")]
[Application(Label="MergeIT",Icon="@mipmap/mergeit",RoundIcon="@mipmap/mergeit")]
public sealed class MergeApplication:Application {
 public MergeApplication(IntPtr h,JniHandleOwnership owner):base(h,owner){}
 public override void OnCreate(){base.OnCreate();PlayGamesSdk.Initialize(this);}
}
#endif
public partial class MainActivity {
 const int ExportCode=510,ImportCode=511;
 bool saving;
 void Notice(string text){if(!IsDestroyed&&!IsFinishing)Toast.MakeText(this,text,ToastLength.Long).Show();}
 string Summary(Game g)=>g.s.done+Lang(" rendelés"," orders"," Aufträge")+"  •  "+g.s.xp+" XP  •  "+g.s.gold+Lang(" érme"," coins"," Münzen");
 void FailedCloud()=>Notice(Lang("A mentés nem érhető el vagy sérült. A helyi játék megmaradt.","Save unavailable or invalid. Local game retained.","Speicherstand fehlt oder ist ungültig. Lokales Spiel bleibt."));
 internal void CloudMenu(){
  var ui=table.ui;
  if(saving||ui.Practicing||ui.Guiding)return;
  var choices=new System.Collections.Generic.List<string>();
  var actions=new System.Collections.Generic.List<Action>();
  void Add(string name,Action action){choices.Add(name);actions.Add(action);}
#if PLAY_GAMES
  Add("Play Games • "+Lang("Mentés","Save","Speichern"),()=>PlayCloud(true));
  Add("Play Games • "+Lang("Betöltés","Load","Laden"),()=>PlayCloud(false));
#endif
  Add(Lang("Mentés fájlba vagy Drive-ra","Save to file or Drive","Datei oder Drive speichern"),()=>Pick(true));
  Add(Lang("Betöltés fájlból vagy Drive-ról","Load from file or Drive","Datei oder Drive laden"),()=>Pick(false));
  if(ui.saves.HasPrevious)Add(Lang("Visszaállítás előtti állás","Before last restore","Vorheriger Stand"),()=>{
   try{ConfirmRestore(ui.saves.Previous(ui.game.r,WorkshopUI.Now));}catch(Exception){FailedCloud();}
  });
  new AlertDialog.Builder(this).SetTitle(Lang("Felhőmentés","Cloud saves","Cloud-Speicher")+"\n"+Summary(ui.game))
   .SetItems(choices.ToArray(),(s,e)=>actions[e.Which]()).SetNegativeButton(Lang("Mégse","Cancel","Abbrechen"),(s,e)=>{}).Show();
 }
 void Pick(bool write){
  var intent=new Intent(write?Intent.ActionCreateDocument:Intent.ActionOpenDocument);
  intent.AddCategory(Intent.CategoryOpenable);intent.SetType(write?"application/octet-stream":"*/*");
  if(write)intent.PutExtra(Intent.ExtraTitle,"MergeIT-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".mit");
  try{StartActivityForResult(intent,write?ExportCode:ImportCode);}catch(ActivityNotFoundException){FailedCloud();}
 }
 protected override void OnActivityResult(int code,Result result,Intent data){
  base.OnActivityResult(code,result,data);
  if(result!=Result.Ok||data?.Data==null||(code!=ExportCode&&code!=ImportCode))return;
  saving=true;
  BeginDocument(code,data.Data,150);
 }
 void BeginDocument(int code,Android.Net.Uri uri,int retries){
  if(IsDestroyed||IsFinishing)return;
  var ui=table?.ui;
  if(ui==null&&retries>0){table.PostDelayed(()=>BeginDocument(code,uri,retries-1),100);return;}
  if(ui==null||ui.Guiding||ui.Practicing){saving=false;FailedCloud();return;}
  try{
   byte[] payload=code==ExportCode?ui.saves.Export(ui.game):null;
   var transfer=new HU.Mergeit.Storage.SaveTransfer();
   transfer.Start(ContentResolver,uri,payload,Saves.Limit);
   CheckDocument(transfer,code);
  }catch(Exception){saving=false;FailedCloud();}
 }
 void CheckDocument(HU.Mergeit.Storage.SaveTransfer transfer,int code){
  if(IsDestroyed||IsFinishing)return;
  var status=transfer.Status();
  if(status==0){table.PostDelayed(()=>CheckDocument(transfer,code),150);return;}
  saving=false;
  if(status<0){FailedCloud();return;}
  if(code==ExportCode){Notice(Lang("Mentés elkészült.","Saved.","Gespeichert."));return;}
  try{ConfirmRestore(table.ui.saves.Preview(table.ui.game.r,transfer.Content(),WorkshopUI.Now));}
  catch(Exception){FailedCloud();}
 }
 void ConfirmRestore(Game next){
  if(IsDestroyed||IsFinishing)return;
  new AlertDialog.Builder(this).SetTitle(Lang("Betöltöd ezt az állást?","Restore this game?","Spielstand laden?"))
   .SetMessage(Lang("Jelenlegi","Current","Aktuell")+"\n"+Summary(table.ui.game)+"\n\n"+Lang("Kiválasztott","Selected","Auswahl")+"\n"+Summary(next)+"\n\n"+
     Lang("A jelenlegi állásról helyi másolat készül.","A local backup of your current game will be kept.","Eine lokale Kopie des jetzigen Spiels bleibt erhalten."))
   .SetNegativeButton(Lang("Mégse","Cancel","Abbrechen"),(s,e)=>{})
   .SetPositiveButton(Lang("Betöltés","Restore","Laden"),(s,e)=>{
    try{table.ui.RestoreBackup(next);Notice(Lang("Játékállás betöltve.","Restored.","Geladen."));}catch(Exception){FailedCloud();}
   }).Show();
 }
#if PLAY_GAMES
 static Task<Java.Lang.Object> WaitFor(Android.Gms.Tasks.Task task)=>Task.Run(()=>Android.Gms.Tasks.TasksClass.Await(task));
 async void PlayCloud(bool write){
  if(saving)return;
  ISnapshotsClient client=null;ISnapshot snapshot=null;
  try{
   saving=true;
   var login=PlayGames.GetGamesSignInClient(this);
   var auth=(await WaitFor(login.IsAuthenticated())).JavaCast<AuthenticationResult>();
   if(!auth.IsAuthenticated)auth=(await WaitFor(login.SignIn())).JavaCast<AuthenticationResult>();
   if(!auth.IsAuthenticated||IsDestroyed)return;
   client=PlayGames.GetSnapshotsClient(this);
   var result=(await WaitFor(client.Open("mergeit-main",write,SnapshotsClient.ResolutionPolicyManual))).JavaCast<SnapshotsClientDataOrConflict>();
   if(result.IsConflict){
    var conflict=result.Conflict;
    var left=conflict.Snapshot;var right=conflict.ConflictingSnapshot;
    var chosen=await ChooseVersion(left.Metadata.Description,right.Metadata.Description);
    if(chosen==0){client.DiscardAndClose(left);client.DiscardAndClose(right);return;}
    result=(await WaitFor(client.ResolveConflict(conflict.ConflictId,chosen==1?left:right))).JavaCast<SnapshotsClientDataOrConflict>();
    if(result.IsConflict)throw new InvalidDataException();
   }
   snapshot=result.Data.JavaCast<ISnapshot>();
   var ui=table.ui;
   if(write){
    if(snapshot.Metadata.LastModifiedTimestamp>0&&!string.IsNullOrEmpty(snapshot.Metadata.Description)){
     if(await ChooseVersion(snapshot.Metadata.Description,Summary(ui.game))!=2)return;
    }
    var bytes=ui.saves.Export(ui.game);
    Android.Util.Log.Info("MergeIT","Export bytes "+bytes.Length);
    if(!await Task.Run(()=>snapshot.SnapshotContents.WriteBytes(bytes)))throw new IOException();
    var update=new SnapshotMetadataChangeBuilder().SetDescription(Summary(ui.game)).SetProgressValue(ui.game.s.done).Build();
    await WaitFor(client.CommitAndClose(snapshot,update));snapshot=null;
    Notice(Lang("Play Games mentés elkészült.","Saved to Play Games.","In Play Games gespeichert."));
   }else{
    var bytes=await Task.Run(()=>snapshot.SnapshotContents.ReadFully());
    ConfirmRestore(ui.saves.Preview(ui.game.r,bytes,WorkshopUI.Now));
   }
  }catch(Exception){FailedCloud();}finally{if(snapshot!=null&&!snapshot.SnapshotContents.IsClosed)client?.DiscardAndClose(snapshot);saving=false;}
 }
 Task<int> ChooseVersion(string one,string two){
  var answer=new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
  if(IsDestroyed||IsFinishing)return Task.FromResult(0);
  new AlertDialog.Builder(this).SetCancelable(false)
   .SetTitle(Lang("Melyik maradjon a felhőben?","Which save should the cloud keep?","Welcher Stand soll bleiben?"))
   .SetItems(new[]{"1 • "+one,"2 • "+two},(s,e)=>answer.TrySetResult(e.Which+1))
   .SetNegativeButton(Lang("Mégse","Cancel","Abbrechen"),(s,e)=>answer.TrySetResult(0)).Show();
  return answer.Task;
 }
#endif
}
