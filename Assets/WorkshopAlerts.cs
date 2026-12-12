using System;
namespace TechEmpire {
public partial class WorkshopUI {
 public bool AlertsOpen {get;private set;}
 public Action<int,bool> ApplyAlerts;
 bool hidePrompt,alreadyOn;
 int alertMask,pressedAlert=-1;
 public void OpenAlerts(int mask,bool hide,bool enabled){
  Cancel();pressedAlert=-1;AlertsOpen=true;
  alertMask=mask==0?3:mask&15;hidePrompt=hide;alreadyOn=enabled;
 }
 int AlertHit(float a,float b){
  if(a<63||a>637)return -1;
  if(b>=327&&b<815&&(b-327)%122<109)return (int)((b-327)/122);
  if(b>=838&&b<=923)return 4;
  if(b>=972&&b<=1060)return a<321?5:a>=338?6:-1;
  return -1;
 }
 void AlertUp(float a,float b){
  int hit=AlertHit(a,b),start=pressedAlert;pressedAlert=-1;
  if(hit<0||hit!=start)return;
  if(hit<4)alertMask^=1<<hit;
  else if(hit==4)hidePrompt=!hidePrompt;
  else {
   if(hit==6&&alertMask==0)return;
   AlertsOpen=false;
   ApplyAlerts?.Invoke(hit==5?0:alertMask,hidePrompt);
  }
  Sound("tap");
 }
 void CheckMark(float x,float y,bool on){
  B(x,y,44,44,on?mint:light,12);
  if(!on)B(x+3,y+3,38,38,ink,10);
  else {p.Line(x+9,y+22,x+19,y+32,5,ink);p.Line(x+17,y+32,x+35,y+12,5,ink);}
 }
 void DrawAlerts(){
  if(p is SoftFocus soft)soft.Fog(0,0,0,0);
  B(0,0,700,1240,unchecked((int)0xb8051127),0);
  B(33,101,634,1057,0x071328,38);B(33,91,634,1055,0x417399,38);B(36,94,628,1049,ink,35);
  B(286,75,128,128,0x285682,64);B(291,80,118,118,blue,60);I(15,350,137,111);
  B(394,93,26,26,gold,13);B(401,100,12,12,white,6);
  T(L("Miről kérsz értesítést?","When should I notify you?","Wann soll ich mich melden?"),350,241,34,mint);
  T(L("Jelöld be, miről szóljon a műhely!","Choose your workshop updates.","Wähle deine Werkstattmeldungen."),350,289,21,light);
  void Row(int index,int art,string title,string sub){
   float y=327+index*122;
   bool on=(alertMask&(1<<index))!=0;
   B(63,y,574,109,on?0x206767:0x233d61,20);
   B(65,y+2,570,105,on?0x17454f:0x192f50,18);
   I(art,123,y+54,85);
   T(title,361,y+37,23,on?mint:white);
   T(sub,361,y+75,18,light);CheckMark(568,y+32,on);
  }
  Row(0,15,L("Állóképesség","Stamina","Ausdauer"),L("Ha teljesen feltöltődött","When your bar is full","Wenn der Balken voll ist"));
  Row(1,97,L("Generátorok","Generators","Geräte"),L("Ha újra gyárthatsz","When a machine recharges","Sobald ein Gerät bereit ist"));
  Row(2,17,L("Napi küldetések","Daily missions","Tagesaufgaben"),L("Új célok és jutalomládák","New goals and chests","Neue Ziele und Kisten"));
  Row(3,68,L("Heti események","Weekly events","Wochenevents"),L("Ha új pályák érkeznek","When new maps arrive","Wenn neue Karten da sind"));
  CheckMark(83,857,hidePrompt);T(L("Ne kérdezd újra indításkor","Don't ask again at launch","Beim Start nicht mehr fragen"),377,879,23);
  Button(L("Kikapcsolva","Off","Aus"),63,972,258,88,blue,white);
  Button(alreadyOn?L("Mentés","Save","Speichern"):L("Bekapcsolás","Enable","Aktivieren"),338,972,299,88,alertMask==0?blue:mint,alertMask==0?light:ink);
  T(L("Később a Beállításokban módosíthatod.","You can change this in Settings.","Später in den Einstellungen änderbar."),350,1101,19,light);
 }
}
}
