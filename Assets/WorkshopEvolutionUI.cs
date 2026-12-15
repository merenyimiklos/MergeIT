using System;
using System.Linq;
namespace TechEmpire {
public partial class WorkshopUI {
 static readonly int[] gradeColors={0xdbeeff,0x63ef9a,0x59bdff,0xd18aff,0xffaf3e,0xff6079,0x63f6eb};
 static readonly string[][] qualityNames={
  "Normál|Kiváló|Ritka|Epikus|Legendás|Mitikus|Kozmikus".Split('|'),
  "Common|Uncommon|Rare|Epic|Legendary|Mythic|Cosmic".Split('|'),
  "Normal|Ungewöhnlich|Selten|Episch|Legendär|Mythisch|Kosmisch".Split('|')};
 static readonly string[][] forms={
  "Kézi készlet|Szerszámosláda|Szerelőpad|Munkaállomás|Automata|Robotkar|Gyártósor|Nanogyár|MI-gyár|Kvantumgyár|Replikátor|Technológiai mag".Split('|'),
  "Starter kit|Toolbox|Workbench|Workstation|Assembler|Robot arm|Factory line|Nanofactory|AI factory|Quantum plant|Replicator|Tech core".Split('|'),
  "Starterset|Werkzeugkiste|Werkbank|Arbeitsplatz|Automat|Roboterarm|Fließband|Nanofabrik|KI-Fabrik|Quantenwerk|Replikator|Technikkern".Split('|')};
 bool evolutionHelp;
 float burstAt=-10;
 int burstSlot,burstColor;
 string burstText;
 int Accent(int level)=>gradeColors[1+(level-1)/2];
 void MachineArt(int g,float a,float b,float size){
  int level=S.stationLevels[g],color=Accent(level);
  float u=size/80;
  if(level>1){
   B(a-38*u,b-33*u,76*u,65*u,ink,15*u);
   for(int side=-1;side<=1;side+=2){
    float px=a+side*32*u;
    B(px-3*u,b-19*u,6*u,37*u,color,3*u);
    if(level>=4)p.Line(px,b-16*u,a+side*21*u,b-32*u,4*u,color);
    if(level>=6)B(px-5*u,b-26*u,10*u,11*u,white,4*u);
    if(level>=8)p.Line(px,b+9*u,a+side*21*u,b+23*u,5*u,color);
    if(level>=10)B(px-8*u,b-5*u,16*u,11*u,gold,5*u);
   }
   for(int i=0;i<level;i++)B(a+(i-(level-1)/2f)*5*u-1.6f*u,b-31*u,3.2f*u,5*u,color,1*u);
  }
  I(97+g,a,b,level==1?size:size*.72f);
  if(level==12)T("★",a,b-25*u,18*u,gold);
 }
 void Stamp(int q,float a,float b){
  if(q==0)return;
  B(a-14,b-14,28,28,ink,10);
  T("★",a,b,20,gradeColors[q]);
  float r=2+(float)Math.Sin(clock*4+a);
  B(a-11-r,b-10-r,2*r,2*r,white,r);
 }
 void MachinePanel(int level){
  int g=station,accent=Accent(level);
  T(L("Gépek","Machines","Geräte"),163,138,33,mint);
  Button(L("Kombó","Combo","Kombo")+"   "+S.combo+"/30   ›",390,106,282,58,blue,white);
  B(24,520,652,89,ink,16);
  MachineArt(g,68,561,78);
  T(forms[S.language][level-1]+"  "+level+"/12",245,540,20,accent);
  T(level==12?"MAX":S.machineXP[g]+" / "+Game.RequiredXP(level)+" XP",245,571,18);
  B(123,591,245,8,blue,4);
  B(123,591,level==12?245:245f*S.machineXP[g]/Game.RequiredXP(level),8,accent,4);
  T(L("Következő","Next tier","Nächste Stufe")+"  "+game.NextTier(g)+"   /   max. "+Game.MaxOutput(level),526,541,18,gold);
  T(game.Capacity(g)+L(" töltet"," charges"," Ladungen")+"    •    "+game.Recharge(g)+" s",526,580,19,light);
  if(level==12)T(L("Maximális szint","Maximum level","Höchste Stufe"),350,982,24,gold);
  else{
   Button(L("Szintlépés","Level up","Aufsteigen")+"  "+game.UpgradePrice(g)+" ●",30,947,322,73,gold);
   Button(L("Tervrajz","Blueprint","Bauplan")+"  × "+S.blueprints,364,947,306,73,S.blueprints>0?mint:blue,S.blueprints>0?ink:light);
  }
 }
 void LevelEffect(int g){
  if(Guiding)return;
  int level=S.stationLevels[g];
  Celebrate(L("Gépszint","Machine level","Gerätestufe")+"  "+level+" / 12",forms[S.language][level-1],Accent(level),97+g);
 }
 void Burst(int slot,string text,int color){
  burstAt=clock;burstText=text;burstColor=color;burstSlot=slot;
 }
 void DrawBurst(){
  float t=(clock-burstAt)/1.15f;
  if(t<0||t>=1||burstText==null||Guiding)return;
  float cx=Left+(burstSlot%R.columns+.5f)*Cell,cy=246+(burstSlot/R.columns+.5f)*Cell;
  if(t<.55f)for(int i=0;i<14;i++){
   float theta=i*2.4f,dist=20+135*t,rad=(1-t*1.8f)*(3+i%4);
   B(cx+dist*(float)Math.Cos(theta)-rad,cy+dist*(float)Math.Sin(theta)-rad,2*rad,2*rad,i%2==0?burstColor:gold,rad);
  }
  float bx=Clamp(cx,158,542),by=cy<375?cy+88-32*t:cy-57-32*t;
  B(bx-143,by-21,286,42,ink,16);T(burstText,bx,by,19,burstColor);
 }
 string ComboName()=>L("Kombó","Combo","Kombo");
 string PrizeAt(int n){
  switch(n){
   case 3:return "+5 ●";
   case 5:return "+2 ⚡";
   case 10:return "+10 ⚡";
   case 15:return L("Dupla tárgy","Double item","Doppeltes Teil");
   case 20:return "+40 ●   +5 ⚡   +1 ◆";
   default:return S.stationLevels.All(l=>l==12)?"+5 ◆":L("+1 tervrajz","+1 blueprint","+1 Bauplan");
  }
 }
 void AfterMerge(int slot){
  int n=S.combo==0?30:S.combo;
  if(!Guiding&&(n==20||n==30)){
   string bonus=n==20?ToolLabel((S.toolDrop+Game.ToolCount-1)%Game.ToolCount):null;
   Celebrate(n==20?L("Kombóláda","Combo chest","Kombokiste"):ComboName()+" ×30",PrizeAt(n),gold,68,bonus);return;
  }
  string reward=n==3||n==5||n==10||n==15?"   "+PrizeAt(n):" / 30";
  Burst(slot,ComboName()+" ×"+n+reward,S.quality[slot]>0?gradeColors[S.quality[slot]]:mint);
 }
 void AfterMake(int g,int slot,int oldLevel){
  Done(slot,"produce");
  if(S.stationLevels[g]>oldLevel){LevelEffect(g);return;}
  int grade=S.quality[slot];
  string msg=grade>0?qualityNames[S.language][grade]+"  +"+Game.Premium(grade)+"%":Name(S.board[slot]);
  if(page==11)Info(msg);
  else if(grade>0||Catalog.Tier(S.board[slot])>1)Burst(slot,msg,gradeColors[grade]);
 }
 void EvolutionHelp(){
  T(ComboName()+"   "+S.combo+" / 30",350,147,34,mint);
  T(L("Minden összevonás számít. Nincs időkorlát.","Every merge counts. No time limit.","Jede Fusion zählt. Kein Zeitlimit."),350,202,21,light);
  int[] stages={3,5,10,15,20,30};
  for(int i=0;i<6;i++){
   float a=28+i%2*328,b=244+i/2*77;
   B(a,b,315,67,blue,16);
   T((S.combo>=stages[i]?"✓ ":"×")+stages[i],a+44,b+33,21,mint);
   T(PrizeAt(stages[i]),a+195,b+33,19,gold);
  }
  T(L("Gyártásonként +1 gép-XP. Szintlépéskor nő a kapacitás.","Each craft gives 1 machine XP. Level up for more charges.","+1 Geräte-XP je Teil. Jede Stufe erhöht den Vorrat."),350,518,19);
  T(L("A tervrajz egy teljes gépszintet ad.","A blueprint grants one machine level.","Ein Bauplan gibt eine ganze Gerätestufe."),350,556,20,mint);
  T(L("Minőség és érmebónusz","Quality and coin bonus","Qualität und Münzbonus"),350,631,27,gold);
  for(int q=1;q<=6;q++){
   float a=28+(q-1)%2*328,b=684+(q-1)/2*70;
   B(a,b,315,60,blue,16);Stamp(q,a+29,b+30);
   T(qualityNames[S.language][q]+"   +"+Game.Premium(q)+"%",a+176,b+30,20,gradeColors[q]);
  }
  T(L("Összevonáskor a jobb minőség marad meg.","Merging keeps the better quality.","Die bessere Qualität bleibt erhalten."),350,923,20);
  T(L("Két azonos csillag javítja a minőséget.","Two matching stars upgrade quality.","Zwei gleiche Sterne erhöhen die Qualität."),350,961,20);
  T(L("Rendelésnél a bónuszok átlaga számít.","Orders use the average bonus.","Aufträge nutzen den mittleren Bonus."),350,999,20,light);
  Button(L("Vissza a gépekhez","Back to machines","Zu den Geräten"),65,1054,570,75,mint);
 }
}
}
