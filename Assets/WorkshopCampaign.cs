using System;
using System.Linq;
namespace TechEmpire {
public partial class Game {
 static readonly int[][] garage={new[]{1,2},new[]{6,5},new[]{6,1},new[]{2,2},new[]{5,5,5},new[]{6,6},new[]{2,5,5},new[]{2,2,5}};
 int[][] recipes;
 void PrepareRecipes(){
  recipes=r.orders.Select(row=>Array.ConvertAll(row.Split(','),int.Parse)).ToArray();
  var list=recipes.ToList();
  for(int tier=1;tier<=10;tier++)for(int family=0;family<Catalog.Families;family++){
   int primary=Catalog.ID(family,tier);
   int side=Catalog.ID((family+3)%Catalog.Families,Math.Max(1,tier-2));
   list.Add(new[]{primary,side});
  }
  // An introductory order for every new family, with a part from the garage.
  for(int f=2;f<Catalog.Families;f++)list.Add(new[]{Catalog.ID(f,1),f%2==0?5:2});
  list.AddRange(garage);
  recipes=list.ToArray();
 }
 public int RecipeCount=>recipes.Length;
 public int BaseCoins(int n)=>n>=RecipeCount-garage.Length?15*recipes[n].Sum(id=>Catalog.Tier(id)==2?2:1)-15:n<r.payouts.Length?r.payouts[n]:25+15*(1<<(Catalog.Tier(recipes[n][0])-1));
 public int BaseXP(int n)=>n>=RecipeCount-garage.Length?BaseCoins(n)/5:n<r.experience.Length?r.experience[n]:5+4*(1<<(Catalog.Tier(recipes[n][0])-1));
 bool Eligible(int n)=>n>=0&&n<RecipeCount&&recipes[n].All(id=>Available(Catalog.Family(id))&&Catalog.Tier(id)<=Math.Min(10,2+s.done/5));
 public void PrepareJobs(){
  int start=RecipeCount-garage.Length;
  int[] first={0,start+1,start+2,start+3,start,start+4,start+5,start+7};
  if(s.active?.Length!=8)s.active=Enumerable.Repeat(-1,8).ToArray();
  for(int i=0;i<8;i++)
   if(!Eligible(s.active[i])||Array.IndexOf(s.active,s.active[i])!=i)s.active[i]=-1;
  for(int i=0;i<8;i++)if(s.active[i]<0)s.active[i]=FreeRecipe(first[i]);
 }
 int FreeRecipe(int candidate){
  for(int i=0;i<RecipeCount;i++){
   int n=(candidate+i)%RecipeCount;
   if(!s.active.Contains(n)&&Eligible(n))return n;
  }
  throw new InvalidOperationException("No available order");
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
 int n=Job(customer);s.gold+=OrderValue(n,ids);
 foreach(int i in ids){s.board[i]=0;s.quality[i]=0;}
 s.xp+=Experience(n);
 var choices=Enumerable.Range(0,RecipeCount).Where(i=>!s.active.Contains(i)&&Eligible(i)).ToArray();
 int newest=StationAt(s.campus);
 var intro=choices.Where(i=>Catalog.Source(recipes[i][0])==newest&&Catalog.Tier(recipes[i][0])==1).ToArray();
 if(s.campus>0&&intro.Length>0&&(s.done==r.milestones[s.campus-1]||s.done%3==1))choices=intro;
 s.active[customer]=choices[(s.done*7+customer*3+s.jobs[customer])%choices.Length];
 s.jobs[customer]++;s.done++;s.dayCount++;s.weekCount++;s.weekOrders++;
 s.open=Math.Min(s.open+1,s.board.Length);return true;
 }
 public bool CanBuild=>s.campus<7&&s.gold>=r.prices[s.campus]&&s.done>=r.milestones[s.campus];
 public bool Build(){
 if(!CanBuild)return false;
 undo=-1;s.gold-=r.prices[s.campus++];s.gems+=2;s.weekCount+=3;
 GiveStamina(10);SyncWorkshop();return true;
 }
 public bool Calendar(long now){
 int d=(int)(now/86400)+1,w=(d+2)/7;bool changed=false;
 if(d>s.day){s.day=d;s.dayCount=s.dayMade=s.dayMerges=s.crateTier=0;s.claimed&=~2;changed=true;}
 if(w>s.week){s.week=w;ResetFestivals();s.weekMade=s.weekMerges=s.weekOrders=s.weekClaims=s.weekCount=0;s.claimed&=~28;changed=true;}
 return changed;
 }
 public int GiftIndex=>s.lastGift==s.day?Math.Max(0,s.streak-1):s.lastGift==s.day-1?s.streak%7:0;
 public int Progress(int k)=>k==0?(s.lastGift<s.day?1:0):k==1?s.dayCount:k<5?s.weekCount:k==5?s.merges:s.discovered.Sum(mask=>Enumerable.Range(0,10).Count(i=>(mask&(1<<i))!=0));
 public static readonly int[] Goals={1,3,5,12,20,25,200},Gold={25,60,100,180,300,150,300},Gems={0,1,2,3,5,3,5};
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
