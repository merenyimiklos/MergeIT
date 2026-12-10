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
long now=1796900000;
g=new Game(r,now);g.Tick(now);
Check(!g.Build(),"campus locked before first job");
int original=g.Job(0);
Check(g.Deliver(4,now)&&g.Job(0)==original&&g.s.jobs[4]==1,"independent customers");
Check(g.Build()&&g.s.campus==1&&g.s.weekCount==4&&g.s.gold==410,"building cost and event points");
Check(!g.Build(),"gate next chapter");
Check(g.Claim(0,now)&&!g.Claim(0,now),"daily gift once");
g.s.weekCount=5;
Check(g.Claim(2,now)&&!g.Claim(2,now)&&!g.Claim(3,now),"chest thresholds");
for(int d=1;d<7;d++)Check(g.Claim(0,now+86400*d)&&g.s.streak==d+1,"streak "+d);
g.Tick(now+86400*8);
Check(g.s.weekCount==0&&!g.Claimed(2)&&g.s.campus==1&&g.GiftIndex==0,"weekly reset and missed day");
g.s.gold=20000;g.s.done=100;
for(int level=2;level<=7;level++)Check(g.Build()&&g.s.campus==level,"campus chapter "+level);
Check(!g.Build(),"final campus capped");
for(int client=0;client<8;client++){
 for(int turn=0;turn<20;turn++){
 Array.Clear(g.s.board);
 foreach(var id in g.Items(client))g.s.board[g.Empty()]=id;
 var before=(int[])g.s.active.Clone();
 Check(g.Deliver(client,now+86400*8)&&g.s.active.Distinct().Count()==8&&Enumerable.Range(0,8).Count(i=>before[i]!=g.s.active[i])==1,"unique orders");
 Check(g.Items(client).All(id=>id>=1&&id<=12),"reachable customer "+client+" job "+turn);
 }}
var folder=Directory.CreateTempSubdirectory();
try{
 var old=new Game(r,now);old.s.version=1;old.s.jobs=null;old.s.active=null;old.s.done=7;old.s.gold=844;
 File.WriteAllText(Path.Combine(folder.FullName,"workshop.json"),JsonSerializer.Serialize(old.s,o));
 var store=new Saves(folder.FullName,a=>JsonSerializer.Serialize(a,o),j=>JsonSerializer.Deserialize<State>(j,o));
 Check(store.Load(g)&&g.s.version==4&&g.s.gold==844&&g.Job(0)==1,"v1 migration");
 store.Save(g);var ui=new WorkshopUI(r,store,null);
 ui.Down(585,155);ui.Drag(100,155);ui.Up(100,155);
 Check(ui.game.s.done==7,"swipe does not deliver");
 ui.Down(211,1200);ui.Up(211,1200);ui.Down(330,120);ui.Up(330,120);ui.Down(250,960);ui.Up(250,960);
 Check(ui.game.s.campus==1&&ui.game.s.weekCount==3,"campus tap");
 ui.Down(430,1090);ui.Up(430,1090);ui.Down(530,600);ui.Up(530,600);
 Check(!ui.game.Claimed(2),"locked event reward");
 Check(store.Load(g)&&g.s.campus==1&&g.s.weekCount==3,"persisted campus");
}finally{folder.Delete(true);}
var cityDir=Directory.CreateTempSubdirectory();
try{
 var store=new Saves(cityDir.FullName,a=>JsonSerializer.Serialize(a,o),j=>JsonSerializer.Deserialize<State>(j,o));
 var previous=new Game(r,now);previous.s.version=2;previous.s.plots=null;previous.s.campus=3;previous.s.gold=480;
 File.WriteAllText(Path.Combine(cityDir.FullName,"workshop.json"),JsonSerializer.Serialize(previous.s,o));
 var ui=new WorkshopUI(r,store,null);
 Check(ui.game.s.version==4&&ui.game.s.plots.Length==8&&ui.game.s.campus==3&&ui.game.s.gold==480,"v2 migration");
 void Tap(float x,float y){ui.Down(x,y);ui.Up(x,y);}
 Tap(211,1200);ui.Down(345,521);ui.Drag(451,590);ui.Up(451,590);
 Check(ui.MapX<0&&ui.MapY<0&&ui.SelectedPlot==-1&&ui.game.s.gold==480,"pan without purchase");
 var z=ui.MapZoom;var x0=ui.MapX+100/z;
 ui.ZoomAt(450,500,1.3f);
 Check(Math.Abs(ui.MapX+100/ui.MapZoom-x0)<.01,"pinch anchor");
 ui.ZoomAt(350,583,100);Check(ui.MapZoom==1.85f,"max zoom");
 ui.ZoomAt(350,583,.001f);Check(ui.MapZoom==.55f,"min zoom");
 Tap(642,210);Check(ui.MapX==0&&ui.MapY==0,"recenter");
 Tap(174,485);Check(ui.SelectedPlot==0,"plot hit");
 Tap(521,1095);Check(ui.game.s.plots[0]==1&&ui.game.s.gold==390,"build store");
 Tap(521,1095);Check(ui.game.s.plots[0]==2&&ui.game.s.gold==210,"upgrade store");
 Tap(521,1095);Check(ui.game.s.gold==210&&ui.game.s.weekCount==6,"reject insufficient funds");
 Check(store.Load(g)&&g.s.plots[0]==2&&g.s.campus==3&&g.s.weekCount==6,"persist city");
 Check(!g.Develop(0,2,now)&&!g.Develop(-1,0,now)&&!g.Develop(8,0,now),"invalid lots and type");
 g.s.gold=50000;
 for(int lot=0;lot<8;lot++){
 int type=lot/2;
 for(int level=lot==0?2:0;level<4;level++)
 Check(g.Develop(lot,type,now)&&g.s.plots[lot]==4*type+level+1,"independent upgrades");
 Check(!g.Develop(lot,type,now),"level cap");
 if(lot==1)Check(!g.Develop(2,0,now),"type limit");
 }
 Check(g.Experience(0)==r.experience[0]+8&&g.Coins(0)==r.payouts[0]+16,"delivery bonuses");
 Check(g.Cooldown==29&&g.EnergyInterval==80,"time bonuses");
 Check(Game.ValidPlots(g.s.plots)&&!Game.ValidPlots(new[]{1,1,1,0,0,0,0,0})&&!Game.ValidPlots(null),"plot validation");
}finally{cityDir.Delete(true);}
var helpDir=Directory.CreateTempSubdirectory();
try{
 var store=new Saves(helpDir.FullName,a=>JsonSerializer.Serialize(a,o),j=>JsonSerializer.Deserialize<State>(j,o));
 var ui=new WorkshopUI(r,store,null);
 void Press(float a,float b){ui.Down(a,b);ui.Up(a,b);}
 Press(202,189);Check(ui.OnBoard&&ui.OpenHelp==0&&ui.game.s.done==0,"missing order inline");
 Press(302,365);Check(ui.OpenHelp==6,"recipe from list");
 Press(620,289);Check(ui.OpenHelp==-1,"dismiss help");
 ui.game.Move(4,5);
 Press(147,131);Check(ui.OnBoard&&ui.OpenHelp==6&&ui.game.s.done==0,"icon never delivers");
 Press(51,145);Check(ui.OpenHelp==0&&ui.game.s.done==0,"portrait never delivers");
 ui.Down(240,190);ui.Drag(120,190);ui.Up(240,190);
 Check(ui.game.s.done==0,"swipe and return never delivers");
 Press(229,192);Check(ui.OnBoard&&ui.OpenHelp==-1&&ui.game.s.done==1&&ui.game.s.gold==550,"one tap delivery");
 Check(store.Load(g)&&g.s.done==1&&g.s.gold==550,"immediate save");
}finally{helpDir.Delete(true);}
var eventDir=Directory.CreateTempSubdirectory();
try{
 var store=new Saves(eventDir.FullName,a=>JsonSerializer.Serialize(a,o),j=>JsonSerializer.Deserialize<State>(j,o));
 g=new Game(r,now);g.Tick(now);g.s.version=3;g.s.festivals=null;g.s.plots[2]=6;g.s.weekCount=4;
 File.WriteAllText(Path.Combine(eventDir.FullName,"workshop.json"),JsonSerializer.Serialize(g.s,o));
 Check(store.Load(g)&&g.s.version==4&&g.s.plots[2]==6&&g.s.weekCount==4&&Game.ValidEvents(g.s.festivals),"v3 festival migration");
 var originalBoard=(int[])g.s.board.Clone();
 for(int m=0;m<4;m++){
 for(int k=0;k<4;k++){
 var f=g.s.festivals[m];var a=f.cells;
 int gold=g.s.gold,xp=g.s.xp,gems=g.s.gems,points=g.s.weekCount;
 Check(f.round==k&&!f.Complete(m),"playable initial puzzle");
 if(m==0){
 for(int value=1;value<=Math.Min(k+1,3);value++){
 while(a.Count(v=>v==value)>=2){
 int i=Array.IndexOf(a,value),j=Array.IndexOf(a,value,i+1);
 Check(g.FestivalMove(m,i,j),"merge match");
 }}}
 if(m==1){
 int wrong=Array.FindIndex(a,v=>v!=a[0]);g.FestivalMove(m,0,0);g.FestivalMove(m,wrong,wrong);
 Check(f.first==-1&&a.All(v=>v>0),"memory mismatch");
 for(int i=0;i<a.Length;i++)if(a[i]!=0){
 int other=Array.IndexOf(a,a[i],i+1);
 g.FestivalMove(m,i,i);g.FestivalMove(m,other,other);
 }}
 if(m==2){
 g.FestivalMove(m,(a[0]+1)%4,0);Check(f.progress==0,"wrong sequence resets");
 foreach(int v in a)Check(g.FestivalMove(m,v,v),"sequence pad");
 }
 if(m==3){
 var solved=FestivalRun.SolvedNetwork(k+3);
 for(int i=0;i<a.Length&&g.s.festivals[m]==f;i++)
 for(int step=0;step<3&&a[i]!=solved[i]&&g.s.festivals[m]==f;step++)g.FestivalMove(m,i,i);
 }
 Check(g.s.festivals[m].round==k+1&&g.s.gold==gold+Game.PrizeCoins(m,k)&&g.s.xp==xp+Game.PrizeXP(m,k)&&g.s.gems==gems+Game.PrizeGems(m,k)&&g.s.weekCount==points+g.FestivalPoints(m),"round payout "+m+"/"+k);
 store.Save(g);Check(store.Load(g)&&g.s.festivals[m].round==k+1,"event resume");
 }
 Check(!g.FestivalMove(m,0,1),"no repeated reward");
 }
 Check(g.s.energy==100&&g.s.board.SequenceEqual(originalBoard),"workshop isolated");
 int savedGold=g.s.gold;
 g.Tick(now+86400*8);Check(g.s.festivals.All(f=>f.round==0)&&g.s.gold==savedGold&&g.s.weekCount==0,"weekly event reset");
}finally{eventDir.Delete(true);}
var drawDir=Directory.CreateTempSubdirectory();
try{
 var store=new Saves(drawDir.FullName,a=>JsonSerializer.Serialize(a,o),j=>JsonSerializer.Deserialize<State>(j,o));
 var ui=new WorkshopUI(r,store,null);
 var screen=new DrawingProbe();
 void Press(float a,float b){ui.Down(a,b);ui.Up(a,b);}
 Press(211,1200);Press(350,335);ui.Draw(screen);
 Check(screen.icons.Contains(80),"city tent opens map selector");
 for(int m=0;m<4;m++){
 for(int k=0;k<4;k++){
 ui.game.s.festivals[m]=FestivalRun.Create(m,ui.game.s.week,k);
 float t=10+40*m+9*k;
 ui.Update(t);Press(509,365+210*m);
 screen.icons.Clear();
 for(int frame=0;frame<100;frame++){ui.Update(t+frame*.07f);ui.Draw(screen);}
 Check(screen.icons.Any(i=>i>=65+4*m&&i<=68+4*m)||m==1,"draw event "+m+" stage "+k);
 if(m==2){Press(515,790);ui.Draw(screen);}
 Press(85,125);
 }}
}finally{drawDir.Delete(true);}
Console.WriteLine(count+" checks passed");

class DrawingProbe:Surface {
 public System.Collections.Generic.HashSet<int> icons=new();
 public void Box(float x,float y,float w,float h,int c,float r){}
 public void Line(float x,float y,float a,float b,float w,int c){}
 public void Text(string t,float x,float y,float size,int c){}
 public void BeginMap(){}
 public void EndMap(){}
 public void Icon(int id,float x,float y,float size){if(id<1||id>80)throw new Exception("Invalid icon");icons.Add(id);}
}
