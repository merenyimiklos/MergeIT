using System;
using System.Collections.Generic;
using System.Linq;
namespace TechEmpire {
public partial class Game {
 public long FullAt=>s.energy>=r.capacity?0:s.tick+(long)(r.capacity-s.energy)*EnergyInterval;
 public void GiveStamina(int count){
  if(count>0)s.energy=(int)Math.Min(int.MaxValue,(long)s.energy+count);
 }
 public int Chest=>Math.Max(0,Math.Min(2,s.crateTier));
 public int MadeGoal=>(Chest==0?3:Chest==1?6:12)+(s.day%3==0?Chest:0);
 public int MergeGoal=>(Chest==0?1:Chest==1?3:6)+(s.day%3==1?Chest:0);
 public int OrderGoal=>Chest+(s.day%3==2&&Chest==2?1:0);
 public int ChestEnergy=>Chest==0?5:Chest==1?10:20;
 public bool CrateReady=>s.crateTier<3&&s.dayMade>=MadeGoal&&s.dayMerges>=MergeGoal&&s.dayCount>=OrderGoal;
 public bool ClaimCrate(long now){
  Calendar(now);if(!CrateReady)return false;
  undo=-1;GiveStamina(ChestEnergy);s.gold+=15*(Chest+1);
  if(Chest==2)s.gems+=2;
  GrantTool();s.crateTier++;return true;
 }
 // Only schedule the next real occurrence of each selected activity.
 public IEnumerable<(long time,int kind)> Reminders(long now,int mask){
  if((mask&1)!=0&&FullAt>now)yield return (FullAt,0);
  if((mask&2)!=0)for(int g=0;g<Catalog.Stations;g++)
   if(Unlocked(g)&&s.stock[g]==0&&s.ready[g]>now)yield return (s.ready[g],1+g);
  if((mask&4)!=0)yield return ((now/86400+1)*86400+8*3600,9);
  if((mask&8)!=0)yield return ((((now/86400+3)/7)*7+4)*86400+8*3600,10);
 }
}
public partial class WorkshopUI {
 public Action Notifications,Privacy;
 public Game LiveGame=>practice??game;
 string StaminaHelp()=>L("Nézd meg a napi ládákat a Jutalomnál!","Check daily chests in Rewards!","Sieh bei den Prämien nach!");
 void ExplainStamina(){
  Info(S.energy>=R.capacity?L("100 alatt indul újra a töltés.","Recharge resumes below 100.","Unter 100 lädt die Energie wieder auf."):StaminaHelp());
 }
 string MissionHint(){
  if(S.crateTier>=3||Guiding)return L("Húzd össze az egyező tárgyakat!","Drag matching items together!","Gleiche Teile verbinden!");
  string prefix=L("Napi láda   •   ","Daily chest   •   ","Tageskiste   •   ");
  if(S.dayMade<game.MadeGoal)return prefix+L("Gyártás","Produce","Erzeugen")+"   "+S.dayMade+"/"+game.MadeGoal;
  if(S.dayMerges<game.MergeGoal)return prefix+L("Összevonás","Merge","Verbinden")+"   "+S.dayMerges+"/"+game.MergeGoal;
  return prefix+L("Átadás","Deliver","Liefern")+"   "+S.dayCount+"/"+game.OrderGoal;
 }
 void DrawCrate(){
  B(26,778,648,359,0x18365b,25);
  int tier=game.Chest;
  int color=tier==0?0xffb378:tier==1?0xc0e6ff:gold;
  string title=L("Bronz|Ezüst|Arany","Bronze|Silver|Gold","Bronze|Silber|Gold").Split('|')[tier];
  T(L("Napi műhelyláda","Daily workshop chest","Tageskiste")+"   •   "+title,350,817,27,color);
  if(S.crateTier>=3){
   I(15,350,932,140);T(L("Mindhárom ládát kinyitottad!","All three chests opened!","Alle drei Kisten geöffnet!"),350,1066,26,mint);return;
  }
  B(55,900,118,86,color,14);B(55,932,118,10,ink,0);B(99,918,30,39,ink,6);T("+",114,937,24,gold);
  void Goal(int i,string titleText,int value,int goal){
   float y=869+45*i;T(titleText,292,y,20);T(Math.Min(goal,value)+" / "+goal,586,y,21,value>=goal?mint:white);
   B(405,y-6,124,12,ink,6);if(value>0||goal==0)B(405,y-6,goal==0?124:124*Math.Min(value,goal)/goal,12,mint,6);
  }
  Goal(0,L("Gyártás","Produce","Erzeugen"),S.dayMade,game.MadeGoal);
  Goal(1,L("Összevonás","Merge","Verbinden"),S.dayMerges,game.MergeGoal);
  if(game.OrderGoal>0)Goal(2,L("Átadás","Deliver","Liefern"),S.dayCount,game.OrderGoal);
  string loot="+"+game.ChestEnergy+L(" állóképesség"," stamina"," Ausdauer")+"   +"+(15*(tier+1))+" ●"+(tier==2?"   +2 ◆":"");
  T(loot+"    +1 "+ToolLabel(S.toolDrop),350,1001,19,gold);
  Button(game.CrateReady?L("Láda kinyitása","Open chest","Kiste öffnen"):L("Küldetés folyamatban","Mission in progress","Aufgabe läuft"),62,1027,576,77,game.CrateReady?mint:blue,game.CrateReady?ink:white);
 }
}
}
