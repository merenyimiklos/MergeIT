using TechEmpire;
using System;
using System.IO;
using System.Text.Json;
using System.Linq;
int count=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;Console.WriteLine("OK "+name);}
var o=new JsonSerializerOptions{IncludeFields=true};
var r=JsonSerializer.Deserialize<Rules>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Balance.json")),o);
var g=new Game(r,100);var s=g.s;
Check(s.board.Length==63&&s.open==56&&s.gold==500&&s.gems==30,"initial state");
Check(!g.Deliver()&&s.board[1]==1,"atomic refusal");
Check(g.Move(4,5)&&s.board[4]==0&&s.board[5]==6,"merge");
Check(g.Deliver()&&s.gold==550&&s.xp==10&&s.open==57,"delivery and unlock");
Check(g.Move(6,0)&&s.board[0]==14&&s.board[6]==13,"swap");
Check(!g.Move(0,62),"locked");
Check(g.Move(0,1)&&s.board[0]==0&&s.board[1]==14,"empty");
Check(!Game.Pair(4,4)&&!Game.Pair(13,13)&&!Game.Pair(5,6),"merge boundaries");
Check(g.Store(10)&&g.Take(0)>=0,"storage");
int slot=Array.IndexOf(s.board,9);
g.Sell(slot);g.Undo();Check(s.gold==550&&s.board[slot]==9,"undo sale");
for(int i=0;i<8;i++)g.Produce(6,100);
Check(s.energy==92&&g.Produce(6,144)==-1&&s.energy==92,"cooldown");
g.Tick(145);Check(s.stock[0]==8,"refill");
g.Tick(339);Check(s.energy==93,"offline remainder");g.Tick(340);Check(s.energy==94,"offline exact");
g.Tick(10000);Check(s.energy==100,"cap");
var dir=Directory.CreateTempSubdirectory();
try{
 var store=new Saves(dir.FullName,a=>JsonSerializer.Serialize(a,o),j=>JsonSerializer.Deserialize<State>(j,o));
 store.Save(g);s.gold++;store.Save(g);var h=new Game(r,100);
 Check(store.Load(h)&&h.s.gold==551&&h.s.board.SequenceEqual(s.board),"save reload");
 File.WriteAllText(Path.Combine(dir.FullName,"workshop.json"),"{");Check(store.Load(h)&&h.s.gold==550,"backup recovery");
}finally{dir.Delete(true);}
for(int i=0;i<s.open;i++)if(s.board[i]==0)s.board[i]=1;
Check(g.Produce(6,10001)<0&&s.energy==100,"full board no charge");
g=new Game(r,100);
for(int k=0;k<12;k++){
 Array.Clear(g.s.board);foreach(var v in g.Needs){Check(v>=1&&v<=12,"reachable tier");g.s.board[g.Empty()]=v;}
 Check(g.Deliver(),"order "+k);}
Check(g.s.open==63,"unlock cap");
Console.WriteLine(count+" checks passed");
