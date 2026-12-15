using System;
using System.Linq;
namespace TechEmpire {
public enum Tool { Split, Clone, Joker, Chip, Super, Capsule, Magnet, Boost, Battery, Freeze }
public partial class Game {
 public const int ToolCount=10;
 public void InitTools(){
  s.version=8;s.tools=Enumerable.Repeat(1,ToolCount).ToArray();
  s.freeCrafts=s.toolDrop=s.capsule=s.capsuleGrade=0;
 }
 static bool ValidTools(State a)=>a.tools?.Length==ToolCount&&a.tools.All(v=>v>=0&&v<=9999)
  &&a.freeCrafts>=0&&a.freeCrafts<=5&&a.toolDrop>=0&&a.toolDrop<ToolCount
  &&(a.capsule==0?a.capsuleGrade==0:Catalog.Item(a.capsule)&&a.capsuleGrade>=0&&a.capsuleGrade<=6);
 public int CraftCost=>s.freeCrafts>0?0:r.cost;
 public void GrantTool(){
  s.tools[s.toolDrop]=Math.Min(9999,s.tools[s.toolDrop]+1);
  s.toolDrop=(s.toolDrop+1)%ToolCount;
 }
 public static bool Targeted(Tool t)=>t>=Tool.Split&&t<=Tool.Capsule;
 // Leave generators in place and keep each quality paired with its item.
 int[] SortedSlots()=>Enumerable.Range(0,s.open).Where(i=>Catalog.Item(s.board[i])||s.board[i]==0)
  .OrderBy(i=>s.board[i]==0?int.MaxValue:Catalog.Family(s.board[i]))
  .ThenBy(i=>Catalog.Tier(s.board[i])).ThenBy(i=>s.quality[i]).ToArray();
 public bool CanTool(Tool t,int i,long now){
  if((uint)t>=ToolCount||s.tools[(int)t]<=0)return false;
  int tier=0;
  if(Targeted(t)){
   if(i<0||i>=s.open||!Catalog.Item(s.board[i])||!Available(Catalog.Family(s.board[i])))return false;
   tier=Catalog.Tier(s.board[i]);
  }
  switch(t){
   case Tool.Split:return tier>1&&Empty()>=0;
   case Tool.Clone:return Empty()>=0;
   case Tool.Joker:return tier<=4;
   case Tool.Chip:return tier<Catalog.Levels;
   case Tool.Super:return tier<=Catalog.Levels-2;
   case Tool.Capsule:return s.capsule==0;
   case Tool.Magnet:
    var slots=SortedSlots();
    return !slots.SequenceEqual(slots.OrderBy(k=>k));
   case Tool.Boost:return Enumerable.Range(0,Catalog.Stations).Any(g=>Unlocked(g)&&s.ready[g]>now);
   case Tool.Battery:return s.energy<=int.MaxValue-25;
   case Tool.Freeze:return s.freeCrafts==0;
   default:return false;
  }
 }
 public bool UseTool(Tool t,int i,long now){
  if(!CanTool(t,i,now))return false;
  int id=Targeted(t)?s.board[i]:0;
  switch(t){
   case Tool.Split:
   case Tool.Clone:
    int j=Empty();
    if(t==Tool.Split)s.board[i]=Catalog.ID(Catalog.Family(id),Catalog.Tier(id)-1);
    s.board[j]=s.board[i];s.quality[j]=t==Tool.Split?0:s.quality[i];Discover(s.board[j]);break;
   case Tool.Joker:
   case Tool.Chip:
   case Tool.Super:
    s.board[i]=Catalog.ID(Catalog.Family(id),Catalog.Tier(id)+(t==Tool.Super?2:1));
    Discover(s.board[i]);break;
   case Tool.Capsule:
    s.capsule=id;s.capsuleGrade=s.quality[i];s.board[i]=s.quality[i]=0;break;
   case Tool.Magnet:
    var sorted=SortedSlots();var targets=sorted.OrderBy(k=>k).ToArray();
    var items=(int[])s.board.Clone();var grades=(int[])s.quality.Clone();
    for(int k=0;k<targets.Length;k++){s.board[targets[k]]=items[sorted[k]];s.quality[targets[k]]=grades[sorted[k]];}
    break;
   case Tool.Boost:
    for(int g=0;g<Catalog.Stations;g++)if(Unlocked(g)&&s.ready[g]>now){s.ready[g]=0;s.stock[g]=Capacity(g);}
    break;
   case Tool.Battery:GiveStamina(25);break;
   case Tool.Freeze:s.freeCrafts=5;break;
  }
  undo=-1;s.tools[(int)t]--;return true;
 }
 public int TakeCapsule(){
  int i=Empty();if(i<0||s.capsule==0)return -1;
  undo=-1;s.board[i]=s.capsule;s.quality[i]=s.capsuleGrade;s.capsule=s.capsuleGrade=0;return i;
 }
}
}
