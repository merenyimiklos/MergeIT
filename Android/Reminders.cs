using System;
using System.Linq;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Widget;
using TechEmpire;
using MergeIT;
[assembly:UsesPermission(Android.Manifest.Permission.PostNotifications)]

public partial class MainActivity {
 const int PermissionRequest=84;
 bool prompted;
 string Lang(string hu,string en,string de)=>new[]{hu,en,de}[table.ui.LiveGame.s.language];
 internal void Prompt(){
  if(prompted||IsFinishing||IsDestroyed||table.ui==null)return;
  prompted=true;
  if(!Reminders.Prefs(this).GetBoolean("hide",false))NotificationOptions();
 }
 internal void NotificationOptions(){
  var prefs=Reminders.Prefs(this);
  int mask=prefs.GetInt("mask",0);
  bool enabled=mask!=0&&Reminders.Allowed(this);
  table.ui.OpenAlerts(mask,prefs.GetBoolean("hide",false),enabled);
 }
 internal void ApplyAlerts(int chosen,bool hide){
   var prefs=Reminders.Prefs(this);
   prefs.Edit().PutBoolean("hide",hide).PutInt("mask",chosen).Apply();
   Reminders.Cancel(this);
   if(chosen==0)return;
   if(OperatingSystem.IsAndroidVersionAtLeast(33)&&CheckSelfPermission(Android.Manifest.Permission.PostNotifications)!=Permission.Granted){
    if(!prefs.GetBoolean("asked",false)||ShouldShowRequestPermissionRationale(Android.Manifest.Permission.PostNotifications)){
     prefs.Edit().PutBoolean("asked",true).Apply();
     RequestPermissions(new[]{Android.Manifest.Permission.PostNotifications},PermissionRequest);return;
    }
   }
   if(!Reminders.Allowed(this)){
    var intent=new Intent(Android.Provider.Settings.ActionAppNotificationSettings);
    intent.PutExtra(Android.Provider.Settings.ExtraAppPackage,PackageName);
    if(intent.ResolveActivity(PackageManager)!=null)StartActivity(intent);
   }
  }
 public override void OnRequestPermissionsResult(int code,string[] permissions,Permission[] results){
  base.OnRequestPermissionsResult(code,permissions,results);
  if(code==PermissionRequest&&(results.Length==0||results[0]!=Permission.Granted)){
   Reminders.Prefs(this).Edit().PutInt("mask",0).Apply();Reminders.Cancel(this);
   Toast.MakeText(this,Lang("Az értesítések kikapcsolva maradtak.","Notifications remain off.","Hinweise bleiben aus."),ToastLength.Long).Show();
  }
 }
 internal void ShowPrivacy(){
  new AlertDialog.Builder(this).SetTitle(Lang("Adatvédelem","Privacy","Datenschutz"))
   .SetMessage(Lang("A MergeIT a készülékeden tárolja a játékállást és a beállításokat. A felhőmentést a választott szolgáltató a saját fiókodban tárolhatja. Nincs hirdetés. Az értesítések helyben készülnek. A játék adatait az Android alkalmazásbeállításaiban törölheted.",
    "MergeIT stores progress and settings locally. Cloud saves may be stored in your account by your chosen provider. No ads. Reminders are generated on the device. Clear app data in Android settings to delete your progress.",
    "MergeIT speichert Spielstand und Einstellungen lokal. Der gewählte Anbieter kann Spielstände in deinem Konto speichern. Keine Werbung. Hinweise entstehen auf dem Gerät. Daten lassen sich in Android löschen."))
   .SetPositiveButton("OK",(s,e)=>{}).Show();
 }
}

[BroadcastReceiver(Enabled=true,Exported=false)]
public sealed class Reminders:BroadcastReceiver {
 const string Channel="mergeit_workshop";
 const int Notice=708;
 internal static ISharedPreferences Prefs(Context c)=>c.GetSharedPreferences("workshop_alerts",FileCreationMode.Private);
 static NotificationManager Manager(Context c)=>(NotificationManager)c.GetSystemService(Context.NotificationService);
 internal static bool Allowed(Context c){
  var nm=Manager(c);
  return nm.AreNotificationsEnabled()&&nm.GetNotificationChannel(Channel)?.Importance!=NotificationImportance.None;
 }
 static PendingIntent Alarm(Context c,int kind,long generation,PendingIntentFlags flags){
  var i=new Intent(c,typeof(Reminders)).PutExtra("kind",kind).PutExtra("generation",generation);
  return PendingIntent.GetBroadcast(c,700+kind,i,flags|PendingIntentFlags.Immutable);
 }
 internal static void Cancel(Context c){
  var prefs=Prefs(c);
  prefs.Edit().PutLong("generation",prefs.GetLong("generation",0)+1).Apply();
  var alarm=(AlarmManager)c.GetSystemService(Context.AlarmService);
  for(int kind=0;kind<=10;kind++){
   var pi=Alarm(c,kind,0,PendingIntentFlags.NoCreate);
   if(pi!=null){alarm.Cancel(pi);pi.Cancel();}
  }
  Manager(c).Cancel(Notice);
 }
 internal static void Schedule(Context c,Game game){
  Cancel(c);
  var prefs=Prefs(c);int mask=prefs.GetInt("mask",0);
  if(mask==0||game==null||!Allowed(c))return;
  int lang=game.s.language;
  prefs.Edit().PutInt("lang",lang).Apply();
  Manager(c).CreateNotificationChannel(new NotificationChannel(Channel,new[]{"Műhely és jutalmak","Workshop and rewards","Werkstatt und Prämien"}[lang],NotificationImportance.Default));
  var am=(AlarmManager)c.GetSystemService(Context.AlarmService);
  long now=WorkshopUI.Now;
  foreach(var entry in game.Reminders(now,mask)){
   var pending=Alarm(c,entry.kind,prefs.GetLong("generation",0),PendingIntentFlags.UpdateCurrent);
   am.Set(AlarmType.RtcWakeup,entry.time*1000,pending);
  }
 }
 public override void OnReceive(Context c,Intent intent){
  var prefs=Prefs(c);
  int k=intent.GetIntExtra("kind",-1);
  if(k<0||k>10||prefs.GetLong("generation",0)!=intent.GetLongExtra("generation",-1)||prefs.GetInt("mask",0)==0||!Allowed(c))return;
  int lang=prefs.GetInt("lang",0);
  string L(string hu,string en,string de)=>new[]{hu,en,de}[lang];
  string message=k==0?L("Az állóképességed teljesen feltöltődött.","Your stamina is full.","Deine Ausdauer ist voll."):
    k==9?L("Új napi küldetések és műhelyládák érkeztek.","New daily missions and chests are available.","Neue Tagesaufgaben und Kisten sind da."):
    k==10?L("Új heti eseménypályák nyíltak a városban.","New weekly events are open in the city.","Neue Wochenevents sind da."):
    Catalog.StationNames[lang][k-1]+L(" • Újra gyárthatsz!"," • Ready to produce!"," • Wieder bereit!");
  var open=new Intent(c,typeof(MainActivity)).AddFlags(ActivityFlags.SingleTop|ActivityFlags.ClearTop);
  var tap=PendingIntent.GetActivity(c,Notice,open,PendingIntentFlags.Immutable|PendingIntentFlags.UpdateCurrent);
  var n=new Notification.Builder(c,Channel).SetSmallIcon(Resource.Drawable.merge_mark)
   .SetContentTitle("MergeIT").SetContentText(message).SetContentIntent(tap).SetAutoCancel(true).SetOnlyAlertOnce(true).Build();
  try{Manager(c).Notify(Notice,n);}catch(Java.Lang.SecurityException){/* Permission revoked during delivery. */}
 }
}
