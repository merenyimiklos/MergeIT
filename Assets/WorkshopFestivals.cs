using System;
using System.Linq;
namespace TechEmpire {
[Serializable] public sealed class FestivalRun {
 public int round,progress,first=-1;
 public int[] cells=Array.Empty<int>();
 public int Width(int mode)=>mode==3?round+3:mode==2?2:4;
 public static FestivalRun Create(int mode,int week,int round=0){
 var f=new FestivalRun{round=round};
 if(round==4)return f;
 var rng=new Random(week*137+mode*31+round*7);
 if(mode==0){
 f.cells=new int[16];for(int i=0;i<(2<<round);i++)f.cells[i]=1;
 }else if(mode==1){
 f.cells=new int[4*(round+1)];
 for(int i=0;i<f.cells.Length;i++)f.cells[i]=1+i/2%4;
 }else if(mode==2){
 f.cells=new int[round+3];
 for(int i=0;i<f.cells.Length;i++)f.cells[i]=rng.Next(4);
 return f;
 }else{
 int n=round+3;f.cells=SolvedNetwork(n);
 for(int i=0;i<f.cells.Length;i++){
 int turns=rng.Next(4);while(turns-->0)f.cells[i]=Rotate(f.cells[i]);}
 if(f.Powered().All(v=>v))f.cells[0]=Rotate(f.cells[0]);
 return f;
 }
 for(int i=f.cells.Length-1;i>0;i--){
 int j=rng.Next(i+1),t=f.cells[i];f.cells[i]=f.cells[j];f.cells[j]=t;
 }
 return f;
 }
 // Ports clockwise from north. Every generated network has a continuous solution.
 public static int[] SolvedNetwork(int n){
 int[] cells=new int[n*n];int prev=-1;
 for(int y=0;y<n;y++)for(int x=0;x<n;x++){
 int i=y*n+(y%2==0?x:n-1-x);
 if(prev>=0){int dir=i-prev==n?2:i>prev?1:3;cells[prev]|=1<<dir;cells[i]|=1<<((dir+2)%4);}
 prev=i;
 }
 return cells;
 }
 public static int Rotate(int mask)=>((mask<<1)&15)|(mask>>3);
 public bool[] Powered(){
 int n=round+3;var live=new bool[cells.Length];int[] queue=new int[cells.Length];
 int tail=1;live[0]=true;
 for(int head=0;head<tail;head++){
 int i=queue[head];
 for(int d=0;d<4;d++){
 if((cells[i]&(1<<d))==0||d==1&&i%n==n-1||d==3&&i%n==0)continue;
 int j=i+(d==0?-n:d==1?1:d==2?n:-1);
 if(j>=0&&j<cells.Length&&!live[j]&&(cells[j]&(1<<((d+2)%4)))!=0){live[j]=true;queue[tail++]=j;}
 }
 }
 return live;
 }
 public bool Valid(int mode){
 if(round<0||round>4||cells==null||progress<0)return false;
 if(round==4)return cells.Length==0;
 if(mode==0)return cells.Length==16&&cells.All(v=>v>=0&&v<=4)&&cells.Sum(v=>v==0?0:1<<(v-1))==(2<<round);
 if(mode==1)return cells.Length==4*(round+1)&&cells.All(v=>v>=0&&v<=4)&&first>=-1&&first<cells.Length&&(first<0||cells[first]!=0);
 if(mode==2)return cells.Length==round+3&&progress<cells.Length&&cells.All(v=>v>=0&&v<4);
 return cells.Length==(round+3)*(round+3)&&cells.All(v=>v>0&&v<16);
 }
 public bool Complete(int mode){
 if(round>=4)return false;
 if(mode==0)return cells.Count(v=>v==Math.Min(4,round+2))==(round==3?2:1);
 if(mode==1)return cells.All(v=>v==0);
 if(mode==2)return progress==cells.Length;
 return Powered().All(v=>v);
 }
}
public partial class Game {
 public static bool ValidEvents(FestivalRun[] a)=>a?.Length==4&&Enumerable.Range(0,4).All(i=>a[i]!=null&&a[i].Valid(i));
 public void ResetFestivals(){s.festivals=Enumerable.Range(0,4).Select(i=>FestivalRun.Create(i,s.week)).ToArray();}
 public int FestivalPoints(int mode)=>mode==s.week%4?3:2;
 public static int PrizeCoins(int mode,int stage)=>(mode==0?60:mode==1?30:mode==2?20:40)*(stage+1);
 public static int PrizeXP(int mode,int stage)=>(mode==1?25:mode==3?15:10)*(stage+1);
 public static int PrizeGems(int mode,int stage)=>(mode==2?2:mode==3?1:0)+(stage==3?3:0);
 public bool FestivalMove(int mode,int from,int to){
 if(mode<0||mode>=4)return false;
 var f=s.festivals[mode];var a=f.cells;
 if(f.round>=4||from<0||from>=(mode==2?4:a.Length))return false;
 switch(mode){
 case 0:
 if(to<0||to>=a.Length||from==to||a[from]==0)return false;
 int old=a[from];
 if(a[to]==old&&old<4){a[to]++;a[from]=0;}else{a[from]=a[to];a[to]=old;}
 break;
 case 1:
 if(a[from]==0||f.first==from)return false;
 if(f.first<0)f.first=from;
 else{if(a[f.first]==a[from])a[f.first]=a[from]=0;f.first=-1;}
 break;
 case 2:
 if(from>3)return false;
 f.progress=a[f.progress]==from?f.progress+1:0;break;
 default:a[from]=FestivalRun.Rotate(a[from]);break;
 }
 if(f.Complete(mode)){
 int r=f.round;s.gold+=PrizeCoins(mode,r);s.xp+=PrizeXP(mode,r);s.gems+=PrizeGems(mode,r);
 s.weekCount+=FestivalPoints(mode);
 s.festivals[mode]=FestivalRun.Create(mode,s.week,r+1);
 }
 return true;
 }
}
}
