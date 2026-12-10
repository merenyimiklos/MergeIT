using System;
using System.Linq;
namespace TechEmpire {
public partial class Game {
 static readonly int[] first={0,1,7,3,6,2,8,4};
 int[][] recipes;
 public void PrepareJobs(){
 if(s.active?.Length==8&&s.active.All(x=>x>=0&&x<r.orders.Length)&&s.active.Distinct().Count()==8)return;
 s.active=Enumerable.Repeat(-1,8).ToArray();
 for(int i=0;i<8;i++){
 int candidate=i==0?s.jobs[0]%6:first[i];
 s.active[i]=FreeRecipe(candidate);
 }
 }
 int FreeRecipe(int candidate){
 for(int i=0;i<r.orders.Length;i++){
 int n=(candidate+i)%r.orders.Length;
 if(!s.active.Contains(n))return n;
 }
 return candidate%r.orders.Length;
 }
 public int Job(int customer)=>s.active[customer];
 public int[] Items(int customer){
 if(recipes==null)recipes=r.orders.Select(row=>Array.ConvertAll(row.Split(','),int.Parse)).ToArray();
 return recipes[Job(customer)];
 }
 public int[] Match(int customer){
 var needed=Items(customer);var ids=new int[needed.Length];
 for(int i=0;i<ids.Length;i++){
 int pos=-1;
 do{pos=Array.IndexOf(s.board,needed[i],pos+1);}while(pos>=0&&Array.IndexOf(ids,pos,0,i)>=0);
 ids[i]=pos;
 }
 return ids;
 }
 public bool Deliver(int customer,long now){
 var ids=Match(customer);if(ids.Any(x=>x<0))return false;
 Calendar(now);undo=-1;
 foreach(int i in ids)s.board[i]=0;
 int n=Job(customer);s.gold+=Coins(n);s.xp+=Experience(n);
 s.active[customer]=FreeRecipe(n+5);s.jobs[customer]++;s.done++;s.dayCount++;s.weekCount++;
 s.open=Math.Min(s.open+1,s.board.Length);return true;
 }
 public bool CanBuild=>s.campus<7&&s.gold>=r.prices[s.campus]&&s.done>=r.milestones[s.campus];
 public bool Build(){
 if(!CanBuild)return false;
 undo=-1;s.gold-=r.prices[s.campus++];s.gems+=2;s.weekCount+=3;
 s.energy=Math.Min(r.capacity,s.energy+10);return true;
 }
 public bool Calendar(long now){
 int d=(int)(now/86400)+1,w=(d+2)/7;bool changed=false;
 if(d>s.day){s.day=d;s.dayCount=0;s.claimed&=~2;changed=true;}
 if(w>s.week){s.week=w;ResetFestivals();s.weekCount=0;s.claimed&=~28;changed=true;}
 return changed;
 }
 public int GiftIndex=>s.lastGift==s.day?Math.Max(0,s.streak-1):s.lastGift==s.day-1?s.streak%7:0;
 public int Progress(int k)=>k==0?(s.lastGift<s.day?1:0):k==1?s.dayCount:k<5?s.weekCount:k==5?s.merges:Enumerable.Range(0,12).Count(i=>(s.seen&(1<<i))!=0);
 public static readonly int[] Goals={1,3,5,12,20,25,12},Gold={25,60,100,180,300,150,300},Gems={0,1,2,3,5,3,5};
 public bool Claimed(int k)=>k==0?s.lastGift>=s.day:((k<5?s.claimed:s.medals)&(1<<k))!=0;
 public int Prize(int k)=>Gold[k]*(k==0?GiftIndex+1:1);
 public bool Claim(int k,long now){
 Calendar(now);if(Claimed(k)||Progress(k)<Goals[k])return false;
 s.gold+=Prize(k);s.gems+=Gems[k];
 if(k==0){s.streak=GiftIndex+1;s.lastGift=s.day;if(s.streak==7)s.gems+=7;}
 else if(k<5)s.claimed|=1<<k;else s.medals|=1<<k;
 return true;
 }
}
}
