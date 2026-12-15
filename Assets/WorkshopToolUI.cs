using System;
namespace TechEmpire {
public partial class WorkshopUI {
 bool toolsOpen,picking;
 int chosenTool,toolSlot=-1;
 string toolAward;
 static readonly string[][] toolNames={
  "Olló|Klónozó|Joker|Fejlesztőchip|Szuperjoker|Kapszula|Mágnes|Gyorsító|Akkumulátor|Fagyasztó".Split('|'),
  "Scissors|Cloner|Joker|Upgrade chip|Super joker|Capsule|Magnet|Accelerator|Battery|Freezer".Split('|'),
  "Schere|Kloner|Joker|Upgradechip|Superjoker|Kapsel|Magnet|Beschleuniger|Akku|Froster".Split('|')};
 string ToolLabel(int k)=>toolNames[S.language][k];
 string ToolInfo(int k){
  switch((Tool)k){
   case Tool.Split:return L("−1 szint, két darab. Az egyik őrzi a minőséget.","Split into two lower parts. One keeps its quality.","Zwei kleinere Teile. Eines behält die Qualität.");
   case Tool.Clone:return L("Azonos másolat egy üres mezőre.","Copy an item to an empty slot.","Genaue Kopie auf ein freies Feld.");
   case Tool.Joker:return L("+1 szint egy 1–4. szintű tárgyra.","+1 tier for a tier 1–4 item.","+1 Stufe für Teile der Stufen 1–4.");
   case Tool.Chip:return L("+1 tárgyszint egészen a 10. szintig.","+1 item tier up to tier 10.","+1 Stufe bis Stufe 10.");
   case Tool.Super:return L("+2 szint egy 1–8. szintű tárgyra.","+2 tiers for a tier 1–8 item.","+2 Stufen für Teile der Stufen 1–8.");
   case Tool.Capsule:return S.capsule!=0?L("Előbb ürítsd ki a kapszulát a Raktárban.","Empty the capsule in Storage first.","Zuerst die Kapsel im Lager leeren."):L("Egy extra hely a Raktárban a kivételig.","Store one extra part until retrieved.","Ein extra Lagerplatz bis zur Entnahme.");
   case Tool.Magnet:return L("Egymás mellé rendezi az azonos tárgyakat.","Group matching parts without merging.","Gleiche Teile ohne Fusion gruppieren.");
   case Tool.Boost:return L("Azonnal feltölti a várakozó gépeket.","Refill all machines on cooldown.","Alle wartenden Geräte sofort aufladen.");
   case Tool.Battery:return L("+25 állóképesség, akár 100 fölé is.","+25 stamina, even beyond 100.","+25 Energie, auch über 100.");
   default:return L("A következő 5 gyártás nem fogyaszt energiát.","The next 5 crafts cost no stamina.","Die nächsten 5 Teile kosten keine Energie.");
  }
 }
 static readonly int[] toolColors={0xff8989,0x71eaff,0xd7a5ff,0x57f7b2,0xffcb53,0x90baff,0xff7878,0xffa653,0x9bea69,0x75edff};
 void ToolIcon(int k,float a,float b){
  int c=toolColors[k];
  B(a-29,b-29,58,58,ink,16);
  void Line(float x,float y,float u,float v,int col,float w=4)=>p.Line(a+x,b+y,a+u,b+v,w,col);
  void Box(float x,float y,float w,float h,int col,float r=4)=>B(a+x,b+y,w,h,col,r);
  switch((Tool)k){
   case Tool.Split:
    Line(-10,10,14,-16,white);Line(10,10,-14,-16,white);
    for(int i=-1;i<=1;i+=2){Box(i*11-8,3,16,16,c,8);Box(i*11-4,7,8,8,ink);}break;
   case Tool.Clone:
    Box(-17,-18,25,26,c);Box(-13,-14,17,18,ink);Box(-7,-6,25,25,c);Line(-2,6,13,6,ink);Line(5,-1,5,13,ink);break;
   case Tool.Joker:case Tool.Super:
    Box(-15,-20,30,40,c);Box(-12,-17,24,34,ink);T("★",a,b,k==4?25:20,c);
    if(k==4){Box(-21,-14,5,5,white);Box(17,9,5,5,white);}break;
   case Tool.Chip:
    for(int i=-10;i<=10;i+=10){Line(i,-20,i,20,c);Line(-20,i,20,i,c);}
    Box(-15,-15,30,30,c);Box(-11,-11,22,22,ink);T("+",a,b,21,c);break;
   case Tool.Capsule:
    Box(-13,-21,26,42,c,13);Box(-9,-17,18,34,ink,9);Box(-9,0,18,17,c,8);Line(-13,0,13,0,white);break;
   case Tool.Magnet:
    Box(-18,-16,36,35,c,13);Box(-9,-20,18,29,ink,8);
    Box(-18,-18,9,10,white,1);Box(9,-18,9,10,white,1);break;
   case Tool.Boost:
    for(int i=-15;i<=0;i+=15){Line(i,-14,i+13,0,c,6);Line(i+13,0,i,14,c,6);}break;
   case Tool.Battery:
    Box(-14,-16,28,36,c);Box(-6,-21,12,6,c);Box(-10,-12,20,28,ink);Wallet.Mark(p,true,a,b+1,22);break;
   case Tool.Freeze:
    for(int i=0;i<6;i++){
     float x=(float)Math.Sin(i*Math.PI/3),y=(float)Math.Cos(i*Math.PI/3);
     Line(0,0,x*21,y*21,c,3);
     for(int d=-1;d<=1;d+=2)Line(x*12,y*12,x*16+y*d*6,y*16-x*d*6,c,3);
    }break;
  }
 }
 bool CanActivate(){
  var t=(Tool)chosenTool;
  if(!Game.Targeted(t))return game.CanTool(t,-1,Now);
  for(int i=0;i<S.open;i++)if(game.CanTool(t,i,Now))return true;
  return false;
 }
 void DrawTools(){
  if(picking){
   B(0,86,700,151,ink,0);ToolIcon(chosenTool,66,156);
   T(ToolLabel(chosenTool),374,130,28,toolColors[chosenTool]);
   T(ToolInfo(chosenTool),374,181,20);
   for(int i=0;i<S.open;i++){
    float a=Left+i%R.columns*Cell,b=246+i/R.columns*Cell;
    if(!game.CanTool((Tool)chosenTool,i,Now))B(a+3,b+3,Cell-6,Cell-6,unchecked((int)0xb0102344),13);
    else if(i==toolSlot){
     B(a+2,b+2,Cell-4,Cell-4,unchecked((int)0x6652edc3),13);
     B(a+Cell-30,b+Cell-30,26,26,ink,12);T("✓",a+Cell-17,b+Cell-17,19,mint);
    }
   }
   B(0,1100,700,140,ink,0);
   Button(L("Vissza","Back","Zurück"),24,1133,191,70,blue,white);
   bool picked=toolSlot>=0;
   Button(picked?L("Használat","Use","Anwenden"):L("Válassz tárgyat","Select a part","Teil wählen"),230,1133,446,70,picked?mint:blue,picked?ink:light);
   return;
  }
  B(0,0,700,1240,unchecked((int)0xe309152b),0);
  B(15,76,670,1090,ink,36);
  T(L("Eszköztár","Toolbox","Werkzeuge"),350,141,37,mint);
  T(L("Utánpótlás a napi és kombóládákból","Refill from daily and combo chests","Nachschub aus Tages- und Kombokisten"),350,198,21,light);
  for(int k=0;k<10;k++){
   float a=32+325*(k%2),b=243+118*(k/2);
   B(a,b,311,105,chosenTool==k?toolColors[k]:blue,21);
   B(a+4,b+4,303,97,chosenTool==k?0x21486a:blue,18);
   ToolIcon(k,a+45,b+51);T(ToolLabel(k),a+188,b+34,22);
   T("× "+S.tools[k],a+188,b+73,21,S.tools[k]>0?toolColors[k]:light);
  }
  T(ToolInfo(chosenTool),350,865,21,white);
  bool ok=CanActivate();
  string status=S.tools[chosenTool]==0?L("Elfogyott","Out of stock","Aufgebraucht"):
   !ok?L("Most nem használható","Unavailable right now","Derzeit nicht nutzbar"):
   L("Felhasználáskor 1 darab fogy.","Uses one charge.","Verbraucht eine Ladung.");
  if(chosenTool==(int)Tool.Freeze&&S.freeCrafts>0)status=L("Ingyenes gyártás","Free crafts","Kostenlose Teile")+" × "+S.freeCrafts;
  T(status,350,925,21,ok?mint:gold);
  Button(L("Bezárás","Close","Schließen"),35,1002,240,88,blue,white);
  Button(Game.Targeted((Tool)chosenTool)?L("Tárgy választása","Choose item","Teil wählen"):L("Használat","Use","Anwenden"),287,1002,378,88,ok?mint:blue,ok?ink:light);
 }
 void ToolsTap(float a,float b){
  Tool t=(Tool)chosenTool;
  if(picking){
   if(b>=1133&&b<=1203&&a>=24&&a<=215){picking=false;toolSlot=-1;return;}
   int i=Hit(a,b);
   if(i>=0){toolSlot=game.CanTool(t,i,Now)?i:-1;return;}
   if(b<1133||b>1203||a<230||a>676||toolSlot<0)return;
  }else{
   if(b>=243&&b<833&&a>=32&&a<=668){
    int col=a>=357?1:0;
    if(a-32-325*col<=311&&(b-243)%118<=105){chosenTool=(int)((b-243)/118)*2+col;Sound("tap");}
    return;
   }
   if(b<1002||b>1090)return;
   if(a>=35&&a<=275){toolsOpen=false;return;}
   if(a<287||a>665||!CanActivate())return;
   if(Game.Targeted(t)){picking=true;toolSlot=-1;return;}
  }
  if(!game.UseTool(t,toolSlot,Now))return;
  int slot=t==Tool.Capsule?-1:toolSlot;
  toolsOpen=picking=false;toolSlot=-1;Done(slot,"reward");
  if(slot>=0)Burst(slot,ToolLabel(chosenTool),toolColors[chosenTool]);else Info(ToolLabel(chosenTool)+"  ✓");
 }
}
}
