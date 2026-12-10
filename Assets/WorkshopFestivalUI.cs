using System;
using System.Linq;
namespace TechEmpire {
public partial class WorkshopUI {
 static readonly string[] festivals={"LAN Party","Retro PC","AI Expo","Fiber Fest"};
 static readonly int[] colors={0xffac55,0xffdb74,0xcfacff,0x55eadf};
 static readonly int[] hosts={20,18,22,19};
 int mode,festivalStart=-1,choice=-1,wrongA=-1,wrongB=-1,won=-1,lit=-1;
 float hideAt,untilLit,showStart=-100;
 FestivalRun Run=>S.festivals[mode];
 int ColorOf=>colors[mode];
 string ModeName(int i)=>L("Aréna|Emlékműhely|Mintalabor|Optikai hálózat","Arena|Memory shop|Pattern lab|Fiber grid","Arena|Gedächtnis|Musterlabor|Glasfasernetz").Split('|')[i];
 string PrizeText(int i,int r)=>"+"+Game.PrizeCoins(i,r)+" ●    +"+Game.PrizeXP(i,r)+" XP"+(Game.PrizeGems(i,r)>0?"    +"+Game.PrizeGems(i,r)+" ◆":"")+"    +"+game.FestivalPoints(i)+" "+L("pont","pts","Pkt.");
 void HubTap(float a,float b){
 if(a<20||a>680)return;
 if(b>=100&&b<178){page=a<350?8:7;return;}
 if(b<263||b>=1103)return;
 mode=(int)((b-263)/210);
 if((b-263)%210>194)return;
 page=10;choice=wrongA=wrongB=won=lit=-1;hideAt=0;showStart=-100;
 if(mode==2&&Run.round<4)showStart=clock+.45f;
 }
 void Hub(){
 Button(L("‹ Város","‹ City","‹ Stadt"),20,101,318,64,blue,white);
 Button(L("Heti ládák","Weekly chests","Wochentruhen")+"  "+S.weekCount,356,101,324,64,mint);
 T(L("Eseménypályák","Event maps","Eventkarten"),350,215,36);
 for(int i=0;i<4;i++){
 float top=263+210*i;int r=S.festivals[i].round;
 B(20,top,660,194,colors[i],25);B(24,top+4,652,186,0x1d385e,22);
 I(hosts[i],101,top+92,135);
 T(festivals[i],310,top+38,30,colors[i]);T(ModeName(i),310,top+79,21);
 for(int j=0;j<4;j++)I(65+4*i+j,204+j*71,top+137,64);
 T(r+" / 4",564,top+42,27);
 T(i==S.week%4?L("Kiemelt +3","Featured +3","Bonus +3"):"+2 "+L("pont","pts","Pkt."),566,top+82,19,colors[i]);
 Button(r==4?L("Kész","Done","Fertig"):r==0?L("Indítás","Play","Start"):L("Folytatás","Resume","Weiter"),476,top+111,174,56,colors[i]);
 }
 T(L("Heti újrakezdés  •  Nincs energiaköltség","Weekly reset  •  No energy needed","Wöchentlich neu  •  Keine Energie nötig"),350,1134,21,light);
 }
 const float LeftEdge=42,TopEdge=323,Span=616;
 int FestivalHit(float a,float b){
 if(Run.round>=4||won>=0||a<LeftEdge||b<TopEdge||a>=LeftEdge+Span||b>=TopEdge+Span)return -1;
 int n=Run.Width(mode);float size=Span/n;
 if(mode==1)b-=(4-Run.cells.Length/4)*size/2;
 if(b<TopEdge)return -1;
 int i=(int)((b-TopEdge)/size)*n+(int)((a-LeftEdge)/size);
 return i<(mode==2?4:Run.cells.Length)?i:-1;
 }
 bool Showing=>mode==2&&clock<showStart+Run.cells.Length*.82f;
 void FestivalUp(float a,float b){
 bool tap=Math.Abs(a-startX)+Math.Abs(b-startY)<25;
 if(tap&&b>=98&&b<174){if(a<195)page=9;else if(a>500)page=8;return;}
 if(won>=0||Run.round>=4){
 if(tap&&b>=770&&b<=875){won=-1;if(Run.round>=4)page=9;else if(mode==2)showStart=clock+.35f;}
 return;
 }
 if(mode==2&&tap&&b>=1050&&b<=1150){showStart=clock+.3f;return;}
 int index=FestivalHit(a,b);
 if(index<0||festivalStart<0||Showing||clock<hideAt)return;
 if(mode!=0&&(!tap||festivalStart!=index))return;
 int round=Run.round,from=index;
 var cells=Run.cells;
 if(mode==0){
 if(tap&&choice<0){if(cells[index]!=0)choice=index;return;}
 from=tap?choice:festivalStart;choice=-1;
 }else if(mode==1&&Run.first>=0&&Run.first!=index&&cells[index]!=0&&cells[Run.first]!=cells[index]){
 wrongA=Run.first;wrongB=index;hideAt=clock+.85f;
 }else if(mode==2){
 lit=index;untilLit=clock+.23f;
 if(Run.cells[Run.progress]!=index){showStart=clock+.65f;Info(L("Próbáld újra!","Try again!","Noch einmal!"));}
 }
 if(!game.FestivalMove(mode,from,index))return;
 if(Run.round!=round){won=round;choice=-1;toastEnd=0;}
 Done();
 }
 void DrawFestival(){
 if(page==9){Hub();return;}
 Button(L("‹ Pályák","‹ Maps","‹ Karten"),20,103,166,60,blue,white);
 T(festivals[mode],350,135,32,ColorOf);
 Button(L("Város","City","Stadt"),515,103,165,60,blue,white);
 if(won>=0||Run.round>=4){
 int r=won>=0?won:3;
 I(68+4*mode,350,400+6*(float)Math.Sin(clock*3),295);
 T(Run.round==4?L("Pálya teljesítve!","Map complete!","Karte geschafft!"):L("Sikeres forduló!","Round complete!","Runde geschafft!"),350,620,37,ColorOf);
 T(won>=0?PrizeText(mode,r):L("A jutalmakat már megkaptad.","Rewards already collected.","Prämien bereits erhalten."),350,692,25);
 Button(Run.round==4?L("Vissza a pályákhoz","Event maps","Eventkarten"):L("Következő forduló","Next round","Nächste Runde"),76,776,548,85,ColorOf);
 return;
 }
 int n=Run.Width(mode);float size=Span/n;
 T(ModeName(mode)+"     "+(Run.round+1)+" / 4",350,211,27,ColorOf);
 string task;
 if(mode==0)task=L("Vond össze a párokat!","Merge pairs!","Paare verbinden!")+"    "+(Run.round==3?2:1)+" ×";
 else if(mode==1)task=L("Találd meg az összes párt!","Match every pair!","Finde alle Paare!");
 else if(mode==2)task=Showing?L("Figyeld a sorrendet!","Watch the sequence!","Reihenfolge merken!"):L("Ismételd meg a sorrendet!","Repeat the pattern!","Muster wiederholen!")+"   "+Run.progress+"/"+Run.cells.Length;
 else task=L("Forgasd el a kábeleket! Köss be minden mezőt.","Rotate cables to connect every tile.","Drehe die Kabel und verbinde alle Felder.");
 T(task,mode==0?290:350,271,23);
 if(mode==0)I(64+Math.Min(4,Run.round+2),527,267,72);
 B(31,312,638,638,0x182f52,28);
 var live=mode==3?Run.Powered():null;
 int count=mode==2?4:Run.cells.Length;
 for(int i=0;i<count;i++){
 float a=LeftEdge+(i%n+.5f)*size,b=TopEdge+(i/n+.5f)*size;
 if(mode==1)b+=(4-count/4)*size/2;
 int v=mode==2?i:Run.cells[i];float half=size*.5f;
 bool pulse=mode==2&&(Showing?clock>=showStart&&(clock-showStart)%.82f<.61f&&Run.cells[Math.Min(Run.cells.Length-1,(int)((clock-showStart)/.82f))]==i:clock<untilLit&&lit==i);
 bool mark=mode==0&&choice==i||mode==1&&Run.first==i||pulse;
 B(a-half+5,b-half+5,size-10,size-10,mark?ColorOf:mode==3&&live[i]?0x136967:blue,17);
 if(mode==0){if(v!=0&&(i!=festivalStart||Math.Abs(x-startX)+Math.Abs(y-startY)<20))I(64+v,a,b,size*.78f);}
 else if(mode==1){
 if(v==0)T("OK",a,b,25,mint);
 else if(mark||clock<hideAt&&(i==wrongA||i==wrongB))I(68+v,a,b,size*.78f);
 else T("?",a,b,48,ColorOf);
 }else if(mode==2){I(73+i,a,b,size*(pulse?.84f:.58f));}
 else{
 int color=live[i]?mint:0x9db0d5;
 for(int d=0;d<4;d++)if((v&(1<<d))!=0)p.Line(a,b,a+(d==1?half:d==3?-half:0),b+(d==0?-half:d==2?half:0),size*.105f,color);
 B(a-10,b-10,20,20,color,10);
 int end=n%2==0?count-n:count-1;
 if(i==0||i==end)I(i==0?77:80,a,b,size*.62f);
 else if(i==n-1||i==count-n+1)I(i==n-1?78:79,a,b,size*.43f);
 }
 }
 if(mode==0&&festivalStart>=0&&Run.cells[festivalStart]>0&&Math.Abs(x-startX)+Math.Abs(y-startY)>=20)
 I(64+Run.cells[festivalStart],x,y-30,size*.86f);
 T(PrizeText(mode,Run.round),350,996,24,gold);
 if(mode==2)Button(L("Mutasd újra","Replay","Wiederholen"),98,1055,504,76,ColorOf);
 else if(mode==0){for(int i=0;i<4;i++){I(65+i,149+i*134,1090,78);if(i<3)T("›",216+i*134,1090,31,light);}}
 else T(mode==1?L("Párok","Pairs","Paare")+"   "+Run.cells.Count(v=>v==0)/2+" / "+count/2:L("Bekötve","Connected","Verbunden")+"   "+live.Count(v=>v)+" / "+count,350,1095,26,ColorOf);
 }
}
}
