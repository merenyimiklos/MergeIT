using System;
using System.Linq;
namespace TechEmpire {
public partial class Game {
 public static int Threshold(int level)=>25*level*(level-1);
 public int Level=>Math.Min(100,(int)((1+Math.Sqrt(1+Math.Max(0,s.xp)*.16))/2));
 public int Due=>Math.Max(0,Level-Math.Max(1,s.paidLevel));
 public int LevelGems=>Level/5-Math.Max(1,s.paidLevel)/5;
 public bool ClaimLevels(){
  int count=Due;if(count==0)return false;
  undo=-1;s.gold+=count*40;GiveStamina(count*5);s.gems+=LevelGems*3;
  s.paidLevel=Level;return true;
 }
 public bool Own(int id)=>(s.rareMask&(1<<id))!=0;
 public int Relics{get{int n=0;for(int bits=s.rareMask&255;bits!=0;bits&=bits-1)n++;return n;}}
 public int NewRare(){
  int id=Relics;
  if(id==8){s.gems+=5;return -1;}
  int start=(s.day+3*id)%8;
  while(Own(start))start=(start+1)%8;
  s.rareMask|=1<<start;return start;
 }
 public bool SpinReady=>s.spinDay<s.day;
 public bool Spin(long now,Random random){
  Calendar(now);if(!SpinReady)return false;
  undo=-1;s.spinDay=s.day;s.spinSlot=random.Next(8);
  switch(s.spinSlot){
   case 0:s.gold+=75;break;
   case 1:GiveStamina(10);break;
   case 2:s.gems+=2;break;
   case 3:s.gold+=120;break;
   case 4:NewRare();break;
   case 5:GiveStamina(20);break;
   case 6:s.gems+=4;break;
   case 7:s.gold+=50;break;
  }
  return true;
 }
 public int WeeklyGoal(int i)=>i==0?35+5*(s.week%3):i==1?18+2*(s.week%3):i==2?7:4;
 public int WeeklyValue(int i)=>i==0?s.weekMade:i==1?s.weekMerges:i==2?s.weekOrders:s.festivals.Sum(f=>f.round);
 public bool WeeklyDone(int i)=>(s.weekClaims&(1<<i))!=0;
 public bool WeeklyReady(int i)=>i>=0&&i<4&&!WeeklyDone(i)&&WeeklyValue(i)>=WeeklyGoal(i);
 public bool ClaimWeekly(int i,long now){
  Calendar(now);if(!WeeklyReady(i))return false;
  undo=-1;s.weekClaims|=1<<i;
  if(i==0)GiveStamina(20);else if(i==1)s.gold+=180;else if(i==2)s.gems+=5;else NewRare();
  return true;
 }
}
public partial class WorkshopUI {
 int rewardTab,lastRelic=-1,lootArt,lootColor,lastLevel;
 bool spinning,celebrating;
 float spinAt,openAt;
 string lootText,lootTitle;

 static readonly string[] wheelText={"75 ●","10 ⚡","2 ◆","120 ●","★","20 ⚡","4 ◆","50 ●"};
 readonly Random wheelRandom=new Random();
 string RareName(int i)=>L("Auróra-mag|Arany modem|Pixelkorona|Neonmátrix|Fényprizma|Időkapszula|Titánkar|Holdlemez",
 "Aurora core|Gold modem|Pixel crown|Neon matrix|Light prism|Time capsule|Titan arm|Moon disk",
 "Aurorakern|Goldmodem|Pixelkrone|Neonmatrix|Lichtprisma|Zeitkapsel|Titanarm|Mondplatte").Split('|')[i];
 string RarePrize(int prev){
  lastRelic=-1;
  for(int i=0;i<8;i++)if(game.Own(i)&&(prev&(1<<i))==0){lastRelic=i;return RareName(i);}
  return "+5 ◆";
 }
 void Celebrate(string title,string text,int color,int art=15,string award=null){
   toolAward=award;
  lootTitle=title;lootText=text;lootColor=color;lootArt=art;
  celebrating=true;openAt=clock;toastEnd=0;Sound("reward");
 }
 void RewardAction(float a,float b){
  if(b>=102&&b<=175&&a>=18&&a<682){rewardTab=(int)((a-18)/166);return;}
  if(rewardTab==1&&b>=940&&b<=1040&&a>=60&&a<=640){
   int prev=S.rareMask;
   if(!game.Spin(Now,wheelRandom))return;
   lootText=S.spinSlot==4?RarePrize(prev):"+"+wheelText[S.spinSlot];
   spinning=true;spinAt=clock;Done(-1,"produce");
  }
  if(rewardTab==2&&a>=447&&a<=660&&b>=295&&b<855){
   int i=(int)((b-295)/140),prev=S.rareMask;
   if(!game.ClaimWeekly(i,Now))return;
   string prize=i==3?RarePrize(prev):WeeklyPrize(i);
   Done();Celebrate(L("Heti küldetés","Weekly mission","Wochenaufgabe"),prize,gold,i==3&&lastRelic>=0?-1-lastRelic:68);
  }
  if(rewardTab==2&&b>=1030&&b<=1115&&a>=43&&a<=657){
   int n=game.Due,gems=game.LevelGems*3;
   if(game.ClaimLevels()){
    Done();Celebrate(L("Szintjutalom","Level reward","Stufenbonus"),"+"+40*n+" ●    +"+5*n+" ⚡"+(gems>0?"    +"+gems+" ◆":""),mint,76);
   }
  }
 }
 void RewardHeader(){
  var titles=L("Napi|Kerék|Heti és XP|Ritkaság","Daily|Wheel|Week & XP|Rare","Täglich|Rad|Woche & XP|Selten").Split('|');
  for(int i=0;i<4;i++){
   bool on=i==rewardTab;Button(titles[i],18+i*166,104,158,65,on?mint:blue,on?ink:white);
   if(i==1&&game.SpinReady||i==2&&(game.Due>0||Enumerable.Range(0,4).Any(game.WeeklyReady)))B(156+i*166,97,16,16,gold,8);
  }
 }
 void DrawExtra(){
  if(rewardTab==1)Wheel();else if(rewardTab==2)Weekly();else RareShelf();
 }
 void Wheel(){
  T(L("Napi szerencsekerék","Daily wheel","Glücksrad"),350,244,34,gold);
  T(L("Napi egy ingyenes pörgetés","One free spin each day","Ein Freidreh pro Tag"),350,301,23,light);
  float q=spinning?Clamp((clock-spinAt)/3,0,1):1;
  double angle=(game.SpinReady?0:Math.PI*2*(5-S.spinSlot/8.0))*(1-Math.Pow(1-q,3));
  B(77,362,546,546,gold,273);B(84,369,532,532,ink,266);
  for(int i=0;i<8;i++){
   double rad=angle+i*Math.PI/4-Math.PI/2;
   int color=i==4?0x834cbd:i%2==0?0x187272:0x29508a;
   for(int j=-23;j<=23;j++){
    double d=rad+j*Math.PI/192;
    p.Line(350,635,350+252*(float)Math.Cos(d),635+252*(float)Math.Sin(d),6,color);
   }
   float x=(float)Math.Cos(rad),y=(float)Math.Sin(rad);
   B(340+x*229,625+y*229,20,20,gold,10);
   T(wheelText[i],350+175*x,635+175*y,i==4?40:25,i==4?gold:white);
  }
  B(266,551,168,168,gold,84);B(273,558,154,154,ink,77);I(15,350,635,135);
  for(int j=0;j<40;j++)B(320+j*.7f,342+j*1.35f,60-j*1.4f,3,0xff8840,1);
  Button(spinning?L("Pörög…","Spinning…","Dreht…"):game.SpinReady?L("Pörgetés","Spin","Drehen"):L("Ma már pörgettél","Already spun today","Heute schon gedreht"),60,940,580,94,game.SpinReady?mint:blue,game.SpinReady?ink:white);
  T(L("8 egyenlő esély   •   ★ Ritka tárgy","8 equal chances   •   ★ Rare item","8 gleiche Chancen   •   ★ Selten"),350,1097,22,light);
 }
 string WeeklyPrize(int i)=>i==0?"+20 ⚡":i==1?"+180 ●":i==2?"+5 ◆":L("★ Ritkaság","★ Rare item","★ Selten");
 void Weekly(){
  T(L("Heti küldetések","Weekly missions","Wochenaufgaben"),350,222,32,mint);
  T(L("Új célok hétfőn","New goals on Monday","Neue Ziele am Montag"),350,265,20,light);
  var titles=L("Gyártás|Összevonás|Átadás|Eseményforduló","Produce|Merge|Deliver|Event rounds","Produktion|Verbinden|Liefern|Eventrunden").Split('|');
  for(int i=0;i<4;i++){
   float y=295+i*140;int goal=game.WeeklyGoal(i),value=Math.Min(goal,game.WeeklyValue(i));
   B(25,y,650,126,blue);T(titles[i],163,y+36,23);T(WeeklyPrize(i),163,y+85,23,gold);
   T(value+" / "+goal,366,y+44,22);B(302,y+79,128,12,ink,6);if(value>0)B(302,y+79,128f*value/goal,12,mint,6);
   bool ready=game.WeeklyReady(i);
   Button(ready?L("Átvesz","Claim","Abholen"):game.WeeklyDone(i)?"✓":L("Folyamatban","In progress","Offen"),447,y+25,210,74,ready?mint:ink,ready?ink:light);
  }
  B(24,874,652,264,0x243b62);
  int level=game.Level,start=Game.Threshold(level),end=Game.Threshold(level+1);
  T(L("Szint","Level","Stufe")+" "+level,154,924,30,gold);
  T(level==100?"MAX":S.xp+" / "+end+" XP",461,924,24);
  B(57,965,586,17,ink,8);B(57,965,level==100?586:Math.Max(1,586f*(S.xp-start)/(end-start)),17,mint,8);
  T(L("Szintenként","Per level","Pro Stufe")+"   +40 ●   +5 ⚡    •    5×  +3 ◆",350,1007,19,light);
  Button(game.Due>0?L("Szintjutalom","Level rewards","Stufenbonus")+" × "+game.Due:L("Nincs átvehető jutalom","No pending rewards","Kein Bonus offen"),43,1030,614,84,game.Due>0?gold:ink,game.Due>0?ink:light);
 }
 void Relic(int id,float cx,float cy,float size){
  float u=size/100;
  const int purple=0xb48cff,sky=0x65ceff,coral=0xff8584;
  void Box(float x,float y,float w,float h,int color,float r=4)=>B(cx+x*u,cy+y*u,w*u,h*u,color,r*u);
  void Line(float x,float y,float a,float b,int color,float width=5)=>p.Line(cx+x*u,cy+y*u,cx+a*u,cy+b*u,width*u,color);
  void Dot(float x,float y,float r,int color)=>Box(x-r,y-r,2*r,2*r,color,r);
  Dot(0,0,45,0x211c4a);
  switch(id){
   case 0:
    for(int i=0;i<8;i++){
     double d=i*Math.PI/4+clock*.45;float x=(float)Math.Sin(d),y=(float)Math.Cos(d);
     Line(x*22,y*22,x*34,y*34,mint);Dot(x*36,y*36,4,white);
    }
    Dot(0,0,24,mint);Dot(0,0,17,blue);Dot(0,0,10,sky);Dot(-4,-4,4,white);break;
   case 1:
    Line(-27,0,-34,-29,gold);Line(27,0,34,-29,gold);
    Box(-36,-10,72,35,0xd78b31,9);Box(-36,-12,72,26,gold,9);
    Box(-27,-5,54,13,ink);
    for(int i=-2;i<=2;i++)Dot(i*10,1,3,i==2?coral:mint);
    break;
   case 2:
    for(int i=-3;i<=3;i++){
     int height=i==0?47:Math.Abs(i)==3?40:Math.Abs(i)==2?24:33;
     Box(i*10-5,16-height,10,height,gold,0);
     if(height>=40)Dot(i*10,11-height,5,coral);
    }
    Box(-32,20,64,7,gold,2);Dot(0,3,7,purple);break;
   case 3:
    for(int i=-2;i<=2;i++)for(int j=-2;j<=2;j++){
     int color=(i+j)%2==0?mint:purple;
     Dot(i*14,j*14,(float)(4.6+Math.Sin(clock*3+i+j)),color);
    }break;
   case 4:
    Line(-42,0,-18,0,white,4);
    for(int i=-1;i<=1;i++)Line(0,0,41,i*16,i==0?mint:i<0?coral:purple,4);
    Line(-30,25,0,-33,sky);Line(0,-33,30,25,white);Line(30,25,-30,25,purple);break;
   case 5:
    Box(-22,-34,44,68,sky,21);Box(-15,-28,30,56,ink,15);
    Line(-10,-19,10,-19,gold,4);Line(-10,-17,10,17,gold,3);Line(10,-17,-10,17,gold,3);Line(-10,19,10,19,gold,4);
    Box(-27,-37,54,10,white);Box(-27,27,54,10,white);break;
   case 6:
    Line(-14,28,-25,-7,sky,15);Line(-25,-7,13,-24,white,13);
    Dot(-25,-7,11,gold);Dot(-25,-7,5,ink);Dot(13,-24,9,purple);
    Line(12,-18,24,-3,sky);Line(24,-3,16,11,white);Line(24,-3,35,8,white);
    Box(-34,23,48,11,purple);break;
   default:
    Dot(0,0,36,sky);Dot(0,0,31,purple);Dot(-5,-5,24,white);Dot(4,-11,19,purple);
    Dot(0,0,11,ink);Dot(0,0,5,sky);break;
  }
 }
 void RareShelf(){
  T(L("Auróra gyűjtemény","Aurora collection","Aurora-Sammlung")+"   "+game.Relics+"/8",350,243,30,gold);
  T(L("Minden ritkaság +1 érme átadásonként","Each item adds 1 coin per delivery","Jedes Stück bringt 1 Münze pro Auftrag"),350,297,21,mint);
  for(int i=0;i<8;i++){
   bool have=game.Own(i);float x=24+i%2*330,y=344+i/2*163;
   B(x,y,318,148,have?0x664991:blue);B(x+4,y+4,310,140,have?0x402c69:0x1b3150);
   if(have){Relic(i,x+67,y+74,112);T("★",x+276,y+35,23,gold);}
   else T("?",x+63,y+75,46,light);
   T(RareName(i),x+206,y+78,21,have?white:light);
  }
  T(L("Forrás: kerék és heti eseményküldetés","Find them on the wheel or weekly events","Aus Rad und Wochenaufgaben"),350,1050,22);
  T(L("Teljes készlet után +5 ◆ jár helyettük.","Full set grants +5 ◆ instead.","Volles Set bringt stattdessen +5 ◆."),350,1101,21,light);
 }
 void RewardUpdate(){
  if(spinning&&(clock<spinAt||clock-spinAt>=3)){
   spinning=false;Celebrate(L("Nyeremény","Prize","Gewinn"),lootText,gold,S.spinSlot==4&&lastRelic>=0?-1-lastRelic:15);
  }
  if(celebrating&&(clock<openAt||clock-openAt>=3.3f))celebrating=false;
 }
 void DrawLoot(){
  float t=Math.Max(0,clock-openAt),q=Clamp((t-.35f)/.5f,0,1);
  B(0,0,700,1240,unchecked((int)0xc508132a),0);
  float x=350+(t<.35f?9*(float)Math.Sin(t*54):0);
  for(int j=0;j<26;j++){
   float d=j*2.4f+t*.42f,r=q*(135+j%6*30);
   B(345+r*(float)Math.Cos(d),511+r*(float)Math.Sin(d)+t*18,10,10,j%2==0?mint:gold,5);
  }
  B(x-127,600,254,144,lootColor,24);B(x-111,619,222,105,ink,15);
  B(x-96,631,192,79,lootColor,10);B(x-28,606,56,56,ink,9);T("★",x,634,30,gold);
  B(x-136,526-189*q,272,77-38*q,lootColor,20);
  B(x-136,579-219*q,272,12,ink,4);
  if(q>0){if(lootArt<0)Relic(-1-lootArt,350,575-98*q,155*q);else I(lootArt,350,575-98*q,155*q);}
  T(lootTitle,350,246,36,white);
  if(q>.65f&&toolAward!=null)T("+1  "+toolAward,350,891,24,mint);
  if(q>.65f){T(lootText,350,834,30,gold);T(L("Koppints a folytatáshoz","Tap to continue","Tippen zum Fortfahren"),350,956,21,light);}
 }
}
}
