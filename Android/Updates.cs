using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using TechEmpire;
using Xamarin.Google.Android.Play.Core.AppUpdate;
using Xamarin.Google.Android.Play.Core.AppUpdate.Install.Model;

public partial class MainActivity {
 const int UpdateRequest=782;
 const string RequiredCode="requiredCode";
 ISharedPreferences versionPrefs;
 IAppUpdateManager updates;
 AppUpdateInfo offer;
 UpdateGate gate;
 int generation;
 bool started,returning,launching,storeFailed,resumed;
 string versionName;
 internal bool Locked=>gate.Blocked;
 void InitUpdates(){
  var pkg=PackageManager.GetPackageInfo(PackageName,PackageInfoFlags.MetaData);
  long code=System.OperatingSystem.IsAndroidVersionAtLeast(28)?pkg.LongVersionCode:pkg.VersionCode;
  versionName=pkg.VersionName;
  versionPrefs=GetSharedPreferences("play_version",FileCreationMode.Private);
  gate=new UpdateGate(code,versionPrefs.GetLong(RequiredCode,0));
 }
 void ResumeUpdates(){
  resumed=true;
  if(!started||returning||(!gate.Checking&&gate.Blocked)){
   started=true;returning=false;launching=false;CheckPlay();
  }
 }
 void CheckPlay(){
  gate.Begin();offer=null;
  int ticket=++generation;
  try{
   updates=AppUpdateManagerFactory.Create(this);
   var task=updates.GetAppUpdateInfo();
   long deadline=SystemClock.ElapsedRealtime()+8000;
   void Poll(){
    if(ticket!=generation||IsDestroyed||IsFinishing)return;
    try{
     if(!task.IsComplete&&SystemClock.ElapsedRealtime()<deadline){
      table.PostDelayed(Poll,120);return;
     }
     if(task.IsComplete&&task.IsSuccessful){
      var info=task.Result.JavaCast<AppUpdateInfo>();
      int status=info.UpdateAvailability();
      bool resume=status==UpdateAvailability.DeveloperTriggeredUpdateInProgress;
      if(resume||status==UpdateAvailability.UpdateAvailable){
       long target=info.AvailableVersionCode();
       gate.Finish(target);
       if(gate.Blocked){
        versionPrefs.Edit().PutLong(RequiredCode,gate.Required).Commit();
        if(info.IsUpdateTypeAllowed(AppUpdateType.Immediate))offer=info;
        if(resume&&offer!=null&&resumed&&HasWindowFocus)StartInstall();
       }
       return;
      }
     }
    }catch(System.Exception){/* Play Store not available on every device. */}
    gate.Finish();
    if(resumed&&!Locked)table.AudioFocus(true);
   }
   table.PostDelayed(Poll,100);
  }catch(System.Exception){gate.Finish();}
 }
 void StartInstall(){
  if(launching||!Locked||gate.Checking)return;
  launching=true;storeFailed=false;
  var info=offer;offer=null;
  if(info!=null){
   try{
    if(updates.StartUpdateFlowForResult(info,this,AppUpdateOptions.DefaultOptions(AppUpdateType.Immediate),UpdateRequest)){
     returning=true;return;
    }
   }catch(System.Exception){}
  }
  try{
   StartActivity(new Intent(Intent.ActionView,Android.Net.Uri.Parse("market://details?id="+PackageName)).SetPackage("com.android.vending"));
   returning=true;
  }catch(System.Exception){
   try{
    StartActivity(new Intent(Intent.ActionView,Android.Net.Uri.Parse("https://play.google.com/store/apps/details?id="+PackageName)));
    returning=true;
   }catch(System.Exception){launching=false;storeFailed=true;}
  }
 }
 internal void UpdateScreen(Table p,int stage,float time){
  Intro.Show(p,stage,time,versionName);
  if(stage!=3||!Locked)return;
  if(gate.Checking){
   p.Text(Lang("Frissítések keresése…","Checking for updates…","Suche nach Updates…"),350,1098,24,0x52edc3);return;
  }
  p.Box(0,0,700,1240,unchecked((int)0xc5061024),0);
  p.Box(46,318,608,610,0x2d567e,36);p.Box(49,321,602,604,0x102344,33);
  p.Icon(15,350,399,147);
  p.Text(Lang("Új verzió érhető el","Update available","Update verfügbar"),350,526,38,0x54f0ca);
  p.Text(Lang("A folytatáshoz frissítsd a MergeIT-et","Update MergeIT to keep playing","Aktualisiere MergeIT zum Weiterspielen"),350,599,25,0xffffff);
  p.Text(Lang("a Google Playen!","on Google Play.","bei Google Play."),350,639,25,0xffffff);
  p.Text(storeFailed?Lang("A Play nem nyílt meg. Próbáld újra!","Couldn't open Play. Try again.","Play nicht erreichbar. Erneut versuchen."):
    "MergeIT  "+versionName+"   •   Google Play",350,697,21,0xb6d5f4);
  p.Box(109,742,482,83,0x52edc3,24);
  p.Text(Lang("Frissítés","Update","Aktualisieren"),350,783,30,0x102344);
  p.Text(Lang("Kilépés","Exit","Beenden"),350,873,25,0xb6d5f4);
 }
 internal void UpdateTap(float x,float y){
  if(gate.Checking||launching||x<109||x>591)return;
  if(y>=742&&y<=825)StartInstall();
  if(y>=838&&y<=910)Finish();
 }
}
