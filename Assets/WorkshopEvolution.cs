using System;
using System.Linq;
namespace TechEmpire {
public partial class Game {
 public const int MaxStation=12;
 public static int RequiredXP(int level)=>12*level;
 public static int MaxOutput(int level)=>1+level/2;
 public int Recharge(int g)=>Math.Max(1,Cooldown-3*(s.stationLevels[g]-1));
 public int UpgradePrice(int g){
  int level=s.stationLevels[g];
  return level==MaxStation?0:(80*level*(RequiredXP(level)-s.machineXP[g])+RequiredXP(level)-1)/RequiredXP(level);
 }
 public void InitEvolution(){
  s.version=7;s.machineXP=new int[Catalog.Stations];s.quality=new int[s.board.Length];
  s.storedQuality=new int[s.bag.Length];s.combo=s.blueprints=0;
 }
 static bool ValidGrades(int[] items,int[] grades)=>grades?.Length==items.Length&&
  Enumerable.Range(0,items.Length).All(i=>grades[i]>=0&&grades[i]<=6&&(grades[i]==0||Catalog.Item(items[i])));
 static bool ValidEvolution(State a)=>a.machineXP?.Length==Catalog.Stations&&a.combo>=0&&a.combo<30&&a.blueprints>=0&&
  Enumerable.Range(0,Catalog.Stations).All(g=>a.machineXP[g]>=0&&a.machineXP[g]<RequiredXP(a.stationLevels[g]))&&
  ValidGrades(a.board,a.quality)&&ValidGrades(a.bag,a.storedQuality);
 void Promote(int g){
  s.machineXP[g]=0;s.stationLevels[g]++;
  if(s.stock[g]>0)s.stock[g]+=2;
 }
 public bool UsePlan(int g){
  if(!Unlocked(g)||s.blueprints<=0||s.stationLevels[g]>=MaxStation)return false;
  undo=-1;s.blueprints--;Promote(g);return true;
 }
 // Guaranteed higher-tier drops, with the next output visible before spending stamina.
 public int NextTier(int g){
  int level=s.stationLevels[g],n=s.machineXP[g]+1;
  if(level==MaxStation)n=Capacity(g)-s.stock[g]+1;
  int interval=level>=8?2:level>=4?3:4;
  if(level==1||n%interval!=0)return 1;
  int k=n/interval;
  if(k%7==0)return MaxOutput(level);
  int tier=2;
  while(k>0&&k%2==0){tier++;k/=2;}
  return Math.Min(tier,MaxOutput(level));
 }
 readonly Random qualityRoll=new Random();
 public static int Grade(int roll)=>roll<1?6:roll<5?5:roll<25?4:roll<125?3:roll<525?2:roll<2025?1:0;
 static readonly int[] premium={0,10,25,50,100,150,200};
 public static int Premium(int grade)=>premium[grade];
 static int Bonus(int value,int grade)=>(value*Premium(grade)+99)/100;
 int soldGrade;
 public int SalePrice(int i){
  int value=1<<(Catalog.Tier(s.board[i])-1);
  return value+Bonus(value,s.quality[i]);
 }
 public int OrderValue(int recipe,int[] ids){
  int value=Coins(recipe);
  int percent=0;
  foreach(int i in ids)if(i>=0)percent+=Premium(s.quality[i]);
  return value+(value*percent+100*ids.Length-1)/(100*ids.Length);
 }
 void MergeBonus(int from,int to){
  int a=s.quality[from],b=s.quality[to];
  s.quality[to]=a==b&&a>0?Math.Min(6,a+1):Math.Max(a,b);
  s.quality[from]=0;
  s.combo=(s.combo+1)%30;
  switch(s.combo){
   case 3:s.gold+=5;break;
   case 5:GiveStamina(2);break;
   case 10:GiveStamina(10);break;
   case 15:s.board[from]=s.board[to];break;
   case 20:GrantTool();s.gold+=40;GiveStamina(5);s.gems++;break;
   case 0:
    if(s.stationLevels.All(l=>l==MaxStation))s.gems+=5;
    else s.blueprints++;
    break;
  }
 }
}
}
