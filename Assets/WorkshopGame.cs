using System;
using System.IO;
using System.Linq;
namespace TechEmpire {
[Serializable] public class Rules {
 public int columns=7,rows=9,locked=7,capacity=100,seconds=120,coins=500,gems=30,charges=8,cooldown=45,storage=8,cost=1;
 public int[] plotCosts={90,180,360,600};
 public int[] prices={120,250,450,700,950,1250,1600}, milestones={1,3,6,10,15,21,28};
 public int[] payouts={50,75,120,160,250,320,30,45,45,55,60,130,110,220,210,90}, experience={10,15,24,32,50,64,6,9,9,11,12,26,22,44,42,18};
 public string[] orders={"6,1,1","10,2","7,3","11,6,2","8,4","12,7,3","9,1","5,2","1,5,9","6,2","10,5","11,3","7,10","12,4","8,11","2,2,6"};
}
[Serializable] public class State {
 public int spinDay,spinSlot,rareMask,paidLevel,weekMade,weekMerges,weekOrders,weekClaims;
 public int tutorial,guideSeen,dayMerges,dayMade,crateTier,reserve;
 public int campus,day,week,dayCount,weekCount,lastGift,streak,claimed,medals,merges;
 public int[] jobs=new int[8],active;
 public int[] plots=new int[8];
 public FestivalRun[] festivals;
 public int[] discovered,stationLevels,output;
 public bool musicOn=true,effectsOn=true;public int musicVolume=35,effectsVolume=65;
 public int[] machineXP,quality,storedQuality;
 public int combo,blueprints;
 public int[] tools;
 public int freeCrafts,toolDrop,capsule,capsuleGrade;
 public int version=8,energy,gold,gems,xp,done,open,phase,language,seen;
 public long tick;
 public int[] board,bag,stock;
 public long[] ready=new long[2];
 public bool vibration=true;
}
public partial class Game {
 public readonly Rules r;
 public State s;
 public int undo=-1,last,price;
 public Game(Rules rules,long now){
 r=rules;
 s=new State{board=new int[r.rows*r.columns],bag=new int[r.storage],energy=r.capacity,gold=r.coins,gems=r.gems,tick=now,stock=new[]{r.charges,r.charges},open=r.rows*r.columns-r.locked};
 int[] start={13,1,1,0,5,5,0,0,2,0,1,0,1,0,1,0,0,0,0,0,1};
 Array.Copy(start,s.board,Math.Min(start.Length,s.open));
 ExpandWorkshop();InitEvolution();InitTools();PrepareRecipes();PrepareJobs();ResetFestivals();
 }
 public bool Valid(State a)=>a!=null&&(a.version==1||(a.version==2||(a.version==3||(a.version==4||(a.version==5||a.version==6||a.version==7||a.version==8)&&ValidWorkshop(a))&&ValidEvents(a.festivals))&&ValidPlots(a.plots))&&a.jobs?.Length==8&&a.jobs.All(x=>x>=0)&&a.campus>=0&&a.campus<=7&&a.streak>=0&&a.streak<=7)&&a.board?.Length==r.rows*r.columns&&a.open>=7&&a.open<=a.board.Length&&a.bag?.Length==r.storage&&a.stock?.Length==(a.version<5?2:8)&&a.ready?.Length==(a.version<5?2:8)&&a.board.All(v=>v==0||v>=13&&v<=(a.version>=5?20:14)||Catalog.Item(v))&&a.board.Count(v=>v==13)==1&&(a.version>=6||a.board.Count(v=>v==14)==1)&&a.bag.All(v=>v==0||Catalog.Item(v))&&a.language>=0&&a.language<3&&a.done>=0&&a.energy>=0&&a.reserve>=0&&a.gold>=0&&a.tick>0&&(a.version<7||ValidEvolution(a))&&(a.version<8||ValidTools(a));
 static bool ValidWorkshop(State a){
  if(a.discovered?.Length!=20||a.stationLevels?.Length!=8||a.output?.Length!=8)return false;
  return Enumerable.Range(0,8).All(g=>a.stationLevels[g]>=1&&a.stationLevels[g]<=(a.version>=7?MaxStation:5)&&a.output[g]>=0&&a.output[g]<Catalog.Outputs[g].Length)
   &&a.musicVolume>=0&&a.musicVolume<=100&&a.effectsVolume>=0&&a.effectsVolume<=100;
 }
 void Discover(int v){
  if(!Catalog.Item(v))return;
  if(v<=12)s.seen|=1<<(v-1);
  s.discovered[Catalog.Family(v)]|=1<<(Catalog.Tier(v)-1);
 }
 public bool Tick(long now){
 bool changed=Calendar(now);
 if(s.energy>=r.capacity)s.tick=now;
 else if(now-s.tick>=EnergyInterval){
 long n=(now-s.tick)/EnergyInterval;
 s.energy=(int)Math.Min(r.capacity,s.energy+n);
 s.tick=s.energy==r.capacity?now:s.tick+n*EnergyInterval;changed=true;}
 for(int i=0;i<s.ready.Length;i++)if(s.ready[i]>0&&now>=s.ready[i]){s.stock[i]=Capacity(i);s.ready[i]=0;changed=true;}
 return changed;
 }
 public int Empty()=>Array.IndexOf(s.board,0,0,s.open);
 public static bool Pair(int a,int b)=>a==b&&Catalog.Item(a)&&Catalog.Tier(a)<10;
 public bool Move(int i,int j){
 if(i<0||j<0||i>=s.open||j>=s.open||i==j||s.board[i]==0)return false;
 int a=s.board[i],b=s.board[j];bool merge=Pair(a,b);if(merge&&!Available(Catalog.Family(a)))return false;undo=-1;if(merge){s.merges++;s.dayMerges++;s.weekMerges++;}
 s.board[i]=merge?0:b;s.board[j]=merge?Catalog.ID(Catalog.Family(a),Catalog.Tier(a)+1):a;if(merge)MergeBonus(i,j);else{int q=s.quality[i];s.quality[i]=s.quality[j];s.quality[j]=q;}
 Discover(s.board[j]);return true;
 }
 public int Produce(int i,long now){
 if(i<0||i>=s.open)return -1;
 int g=s.board[i]-13;
 return g>=0&&g<Catalog.Stations?Make(g,now):-1;
 }
 public int Order=>Job(0);
 public int[] Needs=>Items(0);
 public int[] Match()=>Match(0);
 public bool Deliver()=>Deliver(0,DateTimeOffset.UtcNow.ToUnixTimeSeconds());
 public bool Store(int i){
 int j=Array.IndexOf(s.bag,0);if(j<0||i<0||!Catalog.Item(s.board[i]))return false;
 undo=-1;s.storedQuality[j]=s.quality[i];s.quality[i]=0;s.bag[j]=s.board[i];s.board[i]=0;return true;
 }
 public int Take(int j){
 int i=Empty();if(i<0||s.bag[j]==0)return -1;
 undo=-1;s.quality[i]=s.storedQuality[j];s.storedQuality[j]=0;s.board[i]=s.bag[j];s.bag[j]=0;return i;
 }
 public bool Sell(int i){
 if(i<0||!Catalog.Item(s.board[i]))return false;
 last=s.board[i];price=SalePrice(i);soldGrade=s.quality[i];s.quality[i]=0;s.gold+=price;s.board[i]=0;undo=i;return true;
 }
 public void Undo(){if(undo>=0){s.board[undo]=last;s.quality[undo]=soldGrade;s.gold-=price;undo=-1;}}
}
public partial class Saves {
 readonly string path;readonly Func<State,string> encode;readonly Func<string,State> decode;
 public Saves(string dir,Func<State,string> write,Func<string,State> read){path=Path.Combine(dir,"workshop.json");encode=write;decode=read;}
 public bool Load(Game game){
 foreach(string f in new[]{path,path+".bak",path+".new"})try{
 if(!File.Exists(f))continue;var state=decode(File.ReadAllText(f));
 if(game.Valid(state)){if(state.version==1){state.jobs=new int[8];state.jobs[0]=state.done%6;state.version=2;}
 if(state.version==2){state.plots=new int[8];state.version=3;}
 game.s=state;if(state.version==3){state.version=4;game.ResetFestivals();}if(state.version==4){game.ExpandWorkshop();state.version=5;}if(state.version<7)game.InitEvolution();if(state.version<8)game.InitTools();game.SyncWorkshop();return true;}
 }catch(Exception){}
 return false;
 }
 public void Save(Game game){
 string json=encode(game.s);
 File.WriteAllText(path+".new",json);
 if(File.Exists(path)){
 bool ok=false;try{ok=game.Valid(decode(File.ReadAllText(path)));}catch(Exception){}
 if(ok){File.Delete(path+".bak");File.Move(path,path+".bak");}else
 File.Delete(path);}
 File.Move(path+".new",path);
 if(!File.Exists(path+".bak"))File.WriteAllText(path+".bak",json);
 }
}
}
