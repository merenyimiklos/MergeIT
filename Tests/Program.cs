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
Check(g.Build(),"open repair shop");g.s.gold=550;Check(s.energy==110,"building bonus above cap");s.energy=100;
Check(g.Move(21,6)&&g.Move(6,0)&&s.board[0]==14&&s.board[6]==13,"swap");
Check(!g.Move(0,62),"locked");
Check(g.Move(0,1)&&s.board[0]==0&&s.board[1]==14,"empty");
Check(Game.Pair(4,4)&&!Game.Pair(Catalog.ID(0,10),Catalog.ID(0,10))&&!Game.Pair(13,13)&&!Game.Pair(5,6),"merge boundaries");
s.board[10]=9;Check(g.Store(10)&&g.Take(0)>=0,"storage");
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
 Array.Clear(g.s.board);foreach(var v in g.Needs){Check(Catalog.Item(v),"reachable tier");g.s.board[g.Empty()]=v;}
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
 Check(g.Items(client).All(id=>Catalog.Item(id)),"reachable customer "+client+" job "+turn);
 }}
var folder=Directory.CreateTempSubdirectory();
try{
 var old=new Game(r,now);old.s.version=1;Array.Clear(old.s.board,21,6);old.s.board[6]=14;Array.Resize(ref old.s.stock,2);Array.Resize(ref old.s.ready,2);old.s.jobs=null;old.s.active=null;old.s.done=7;old.s.gold=844;
 File.WriteAllText(Path.Combine(folder.FullName,"workshop.json"),JsonSerializer.Serialize(old.s,o));
 var store=new Saves(folder.FullName,a=>JsonSerializer.Serialize(a,o),j=>JsonSerializer.Deserialize<State>(j,o));
 Check(store.Load(g)&&g.s.version==8&&g.s.gold==844&&g.Job(0)==0,"v1 migration");
 store.Save(g);var ui=new WorkshopUI(r,store,null);ui.Down(160,1145);ui.Up(160,1145);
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
 var previous=new Game(r,now);previous.s.version=2;Array.Clear(previous.s.board,21,6);previous.s.board[6]=14;Array.Resize(ref previous.s.stock,2);Array.Resize(ref previous.s.ready,2);previous.s.plots=null;previous.s.campus=3;previous.s.gold=480;
 File.WriteAllText(Path.Combine(cityDir.FullName,"workshop.json"),JsonSerializer.Serialize(previous.s,o));
 var ui=new WorkshopUI(r,store,null);ui.Down(160,1145);ui.Up(160,1145);
 Check(ui.game.s.version==8&&ui.game.s.plots.Length==8&&ui.game.s.campus==3&&ui.game.s.gold==480,"v2 migration");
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
 var seed=new Game(r,now);
 store.Save(seed);
 var ui=new WorkshopUI(r,store,null);ui.Down(160,1145);ui.Up(160,1145);
 void Press(float a,float b){ui.Down(a,b);ui.Up(a,b);}
 Check(ui.ClientAt(0)==4,"ready customer first");
 Press(536,189);Check(ui.OnBoard&&ui.OpenHelp==0&&ui.game.s.done==0,"missing order inline");
 Press(302,365);Check(ui.OpenHelp==6,"recipe from list");
 Press(620,289);Check(ui.OpenHelp==-1,"dismiss help");
 ui.Down(446,290);ui.Up(540,290);Check(ui.ClientAt(0)==0,"newly ready first");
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
 g=new Game(r,now);g.Tick(now);g.s.version=3;Array.Clear(g.s.board,21,6);g.s.board[6]=14;Array.Resize(ref g.s.stock,2);Array.Resize(ref g.s.ready,2);g.s.festivals=null;g.s.plots[2]=6;g.s.weekCount=4;
 File.WriteAllText(Path.Combine(eventDir.FullName,"workshop.json"),JsonSerializer.Serialize(g.s,o));
 Check(store.Load(g)&&g.s.version==8&&g.s.plots[2]==6&&g.s.weekCount==4&&Game.ValidEvents(g.s.festivals),"v3 festival migration");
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
 var ui=new WorkshopUI(r,store,null);ui.Down(160,1145);ui.Up(160,1145);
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
var catalog=new Game(r,now);
catalog.s.campus=7;catalog.SyncWorkshop();
Check(catalog.RecipeCount==242,"242 recipes");
for(int station=0;station<Catalog.Stations;station++){
 int output=0;
 foreach(int family in Catalog.Outputs[station]){
  catalog.s.output[station]=output++;
  int pos=catalog.Make(station,now);
  Check(pos>=0&&catalog.s.board[pos]==Catalog.ID(family,1),"generator family "+family);
  for(int tier=1;tier<10;tier++){
   int id=Catalog.ID(family,tier);int other=catalog.Empty();catalog.s.board[other]=id;
   Check(catalog.Move(other,pos)&&catalog.s.board[pos]==Catalog.ID(family,tier+1)&&catalog.Found(catalog.s.board[pos]),"tier progression");
  }
  int top=catalog.s.board[pos];Check(!Game.Pair(top,top)&&Catalog.Source(top)==station,"cap and source");
  Check(catalog.Sell(pos),"sell high tier");catalog.Undo();Check(catalog.s.board[pos]==top,"undo high tier");
  Check(catalog.Store(pos),"store high tier");int take=catalog.Take(0);catalog.s.board[take]=0;
 }
}
Check(catalog.s.discovered.All(bits=>bits==1023),"all 200 discovered");
catalog.s.done=45;
for(int recipe=16;recipe<216;recipe++){
 catalog.s.active[0]=recipe;
 var needs=catalog.Items(0);
 int expected=Catalog.ID((recipe-16)%20,1+(recipe-16)/20);
 Check(needs[0]==expected,"customer requests catalog tier");
 for(int n=0;n<needs.Length;n++)catalog.s.board[catalog.Empty()]=needs[n];
 int before=catalog.s.gold;
 Check(catalog.Deliver(0,now)&&catalog.s.gold==before+catalog.Coins(recipe),"deliver catalog order");
}
var legacy=new Game(r,now);legacy.s.version=4;Array.Clear(legacy.s.board,21,6);legacy.s.board[6]=14;legacy.s.board[3]=11;legacy.s.bag[0]=4;
legacy.s.stock=new[]{2,0};legacy.s.ready=new[]{0L,now+45};legacy.s.seen=4095;
var upgradeDir=Directory.CreateTempSubdirectory();
try{
 var saves=new Saves(upgradeDir.FullName,a=>JsonSerializer.Serialize(a,o),j=>JsonSerializer.Deserialize<State>(j,o));
 File.WriteAllText(Path.Combine(upgradeDir.FullName,"workshop.json"),JsonSerializer.Serialize(legacy.s,o));
 Check(saves.Load(catalog)&&catalog.s.stock.Length==8&&catalog.s.stock[0]==2&&catalog.s.ready[1]==now+45&&catalog.s.board[3]==11&&catalog.s.bag[0]==4&&catalog.Found(12),"v4 inventory and timer migration");
 var ui=new WorkshopUI(r,saves,null);ui.Down(160,1145);ui.Up(160,1145);ui.Down(100,45);ui.Up(100,45);
 ui.Down(552,279);ui.Up(552,279);ui.Down(170,662);ui.Drag(460,662);ui.Up(460,662);
 Check(!ui.game.s.musicOn&&ui.game.s.effectsVolume>70&&saves.Load(catalog)&&!catalog.s.musicOn&&catalog.s.effectsVolume==ui.game.s.effectsVolume,"persistent independent audio controls");
}finally{upgradeDir.Delete(true);}
var story=new Game(r,now);
int[] expectedCounts={2,3,8,13,16,17,18,20};
for(int chapter=0;chapter<8;chapter++){
 Check(story.s.campus==chapter&&Enumerable.Range(0,20).Count(story.Available)==expectedCounts[chapter],"family unlocks "+chapter);
 Check(story.s.board.Count(v=>v>=13&&v<=20)==chapter+1,"station count "+chapter);
 for(int m=0;m<8;m++){
  if(!story.Unlocked(m))Check(!story.ImproveStation(m)&&!story.PlaceStation(m)&&story.Make(m,now)<0,"locked station");
  for(int j=0;j<Catalog.Outputs[m].Length;j++){
   story.s.output[m]=j;
   int energy=story.s.energy;
   if(!story.Available(Catalog.Outputs[m][j]))Check(story.Make(m,now)<0&&story.s.energy==energy,"locked output");
  }
  story.s.output[m]=0;
 }
 for(int turn=0;turn<48;turn++){
  int client=turn%8;
  Check(story.s.active.Distinct().Count()==8&&Enumerable.Range(0,8).SelectMany(story.Items).All(v=>story.Available(Catalog.Family(v))&&story.Unlocked(Catalog.Source(v))),"all ingredients available");
  foreach(int v in story.Items(client))story.s.board[story.Empty()]=v;
  Check(story.Deliver(client,now),"story delivery");
 }
 if(chapter<7)Check(story.Build(),"story expansion");
}
var migration=Directory.CreateTempSubdirectory();
try{
 var store=new Saves(migration.FullName,a=>JsonSerializer.Serialize(a,o),j=>JsonSerializer.Deserialize<State>(j,o));
 var old=new Game(r,now);old.s.version=5;old.s.output[0]=3;old.s.stationLevels[7]=4;
 for(int m=1;m<8;m++)old.s.board[20+m]=13+m;
 old.s.bag[0]=Catalog.ID(18,6);old.s.active=new[]{0,1,7,3,6,2,8,4};
 store.Save(old);
 var updated=new Game(r,now);
 Check(store.Load(updated)&&updated.s.version==8&&updated.s.output[0]==0&&updated.s.stationLevels[7]==4&&updated.s.bag[0]==old.s.bag[0],"preserve v5 upgrades and items");
 Check(updated.Job(0)==0&&updated.Job(2)==7&&updated.s.active.Distinct().Count()==8&&Enumerable.Range(0,8).SelectMany(updated.Items).All(v=>updated.Available(Catalog.Family(v))),"repair only blocked v5 orders");
 Check(updated.s.board.Count(v=>v>=13&&v<=20)==1,"remove premature v5 stations");
}finally{migration.Delete(true);}
var tourDir=Directory.CreateTempSubdirectory();
try{
 var store=new Saves(tourDir.FullName,a=>JsonSerializer.Serialize(a,o),j=>JsonSerializer.Deserialize<State>(j,o));
 var ui=new WorkshopUI(r,store,null);
 void DragTo(float x,float y,float a,float b){ui.Down(x,y);ui.Drag(a,b);ui.Up(a,b);}
 void Tap(float x,float y)=>DragTo(x,y,x,y);
 var probe=new DrawingProbe();
 void Step(int i,Action act,bool restart){
  if(restart)ui=new WorkshopUI(r,store,null);
  Check(ui.Guiding&&ui.game.s.tutorial==i,"checkpoint "+i);
  ui.Update(i);ui.Draw(probe);
  if(i==8){
   DragTo(444,290,255,290);
   Check(ui.game.s.board[4]==5&&ui.game.s.board[5]==5&&ui.game.s.tutorial==8,"invalid drag cannot alter board");
  }
  act();
  Check(i==ui.GuideLength?!ui.Guiding:ui.game.s.tutorial==i+1,"step "+i+" "+ui.GuideAction);
 }
 void Tour(bool restart){
  Step(1,()=>Tap(485,1145),restart);
  Step(2,()=>Tap(485,1145),restart);
  Step(3,()=>DragTo(550,152,145,152),restart);
  Step(4,()=>Tap(60,153),restart);
  Step(5,()=>Tap(349,468),restart);
  Step(6,()=>Tap(485,1145),restart);
  Step(7,()=>Tap(623,288),restart);
  Step(8,()=>DragTo(444,290,540,290),restart);
  Step(9,()=>Tap(219,193),restart);
  Step(10,()=>Tap(485,374),restart);
  Step(11,()=>Tap(67,292),restart);
  Step(12,()=>Tap(160,292),restart);
  Step(13,()=>Tap(484,1132),restart);
  Step(14,()=>Tap(346,1201),restart);
  Step(15,()=>Tap(109,389),restart);
  Step(16,()=>Tap(86,1132),restart);
  Step(17,()=>Tap(507,661),restart);
  Step(18,()=>Tap(350,885),restart);
  Step(19,()=>Tap(485,374),restart);
  Step(20,()=>Tap(478,1201),restart);
  Step(21,()=>Tap(622,318),restart);
  Step(22,()=>Tap(610,1201),restart);
  Step(23,()=>Tap(485,1145),restart);
  Step(24,()=>Tap(214,1201),restart);
  Step(25,()=>Tap(565,216),restart);
  Step(26,()=>Tap(224,1103),restart);
  Step(27,()=>Tap(485,374),restart);
  Step(28,()=>Tap(350,126),restart);
  Step(29,()=>Tap(485,1145),restart);
  Step(30,()=>Tap(349,952),restart);
  Step(31,()=>Tap(485,1145),restart);
  Step(32,()=>Tap(574,126),restart);
  Step(33,()=>Tap(485,374),restart);
  Step(34,()=>Tap(350,971),restart);
  Step(35,()=>Tap(485,1145),restart);
  Step(36,()=>Tap(485,374),restart);
  Step(37,()=>Tap(134,44),restart);
  Step(38,()=>Tap(485,1145),restart);
  Step(39,()=>Tap(485,1145),restart);
  Step(40,()=>Tap(82,1201),restart);
  Step(41,()=>Tap(67,574),restart);
  Step(42,()=>Tap(485,1145),restart);
 }
 int selectedAlerts=-1;bool hidden=false;
 ui.ApplyAlerts=(mask,hide)=>{selectedAlerts=mask;hidden=hide;};
 ui.OpenAlerts(0,false,false);ui.Draw(probe);
 Tap(470,1145);Check(ui.AlertsOpen&&ui.game.s.tutorial==1,"modal blocks tutorial");
 Tap(320,624);Tap(229,881);Tap(460,1006);
 Check(!ui.AlertsOpen&&selectedAlerts==7&&hidden,"custom notification options");
 ui.OpenAlerts(7,true,true);Tap(245,885);Tap(180,1015);
 Check(selectedAlerts==0&&!hidden&&!ui.AlertsOpen,"off and ask again");
 Tap(70,290);Check(ui.game.s.energy==100&&ui.game.s.tutorial==1,"guide blocks stray tap");
 Tour(true);
 Check(ui.game.s.done==1&&ui.game.s.campus==1&&ui.game.s.board.Contains(9)&&ui.game.s.gold==430,"live guide rewards");
 Tap(105,50);Tap(160,192);
 Check(ui.Practicing,"replay isolated");
 Tour(false);
 Check(!ui.Practicing&&store.Load(g)&&g.s.done==1&&g.s.gold==430&&g.s.campus==1,"practice preserves live progress");
 Tap(210,1201);Tap(350,335);
 for(int m=0;m<4;m++){
  Tap(510,365+210*m);Check(ui.GuideAction=="hint","first festival guide");ui.Draw(probe);
  Tap(480,370);Tap(85,125);Tap(510,365+210*m);Check(!ui.Guiding,"no repeated festival tip");Tap(85,125);
 }
 ui.game.s.done=3;Tap(210,1201);Tap(350,120);Tap(350,955);
 Check(ui.GuideAction=="hint"&&ui.game.s.campus==2,"chapter unlock guide");
 Tap(480,1145);Check(!ui.Guiding,"dismiss chapter hint");
 g.s.tutorial=0;store.Save(g);ui=new WorkshopUI(r,store,null);
 Check(ui.GuideAction=="offer","offer practice on upgrade");
 Tap(480,1145);Tap(480,1145);Tap(155,1145);
 Check(!ui.Guiding&&!ui.Practicing&&store.Load(g)&&g.s.gold==430&&g.s.tutorial==-1,"skip persists on upgrade");
 var fresh=new Game(r,now);fresh.s.tutorial=8;store.Save(fresh);
 ui=new WorkshopUI(r,store,null);Tap(150,1145);
 Check(!ui.Guiding&&ui.game.s.tutorial==-1&&ui.game.s.board[4]==5,"skip mid tutorial without merge");
 Tap(105,50);Tap(490,190);
 Check(store.Load(g)&&g.s.tutorial==-2,"turn tips back on");
}finally{tourDir.Delete(true);}
var stamina=new Game(r,now);
stamina.Tick(now);
Check(!stamina.ClaimCrate(now)&&!stamina.CrateReady,"no early chest");
for(int i=0;i<3;i++)Check(stamina.Make(0,now)>=0,"mission production");
Check(stamina.Move(4,5)&&stamina.CrateReady,"daily merge");
Check(stamina.ClaimCrate(now)&&stamina.s.reserve==0&&stamina.s.energy==102&&stamina.s.gold==515,"chest overflow");
Check(!stamina.ClaimCrate(now),"no double claim or wasted reserve");
var extra=new Game(r,now);
extra.s.reserve=2;extra.SyncWorkshop();extra.SyncWorkshop();
extra.Tick(now+86400);
Check(extra.s.energy==102&&extra.s.reserve==0&&!extra.Reminders(now,1).Any(),"legacy reserve migrates once and persists offline");
for(int i=0;i<2;i++)Check(extra.Make(0,now+86400)>=0,"spend overcap");
extra.Tick(now+172800);
Check(extra.s.energy==100&&extra.FullAt==0,"no passive recharge at 100");
Check(extra.Make(0,now+172801)>=0&&extra.s.energy==99,"drop below cap");
extra.Tick(now+172800+extra.EnergyInterval);
Check(extra.s.energy==99,"no banked time");
extra.Tick(now+172801+extra.EnergyInterval);
Check(extra.s.energy==100,"full interval recharges one");
stamina.s.energy=0;
Check(stamina.Make(0,now)<0&&stamina.s.stock[0]==5,"empty stamina blocks charged machine");
stamina.GiveStamina(2);Check(stamina.s.energy==2&&stamina.s.reserve==0,"add reward");
stamina.s.stock[0]=0;stamina.s.ready[0]=now+45;
Check(stamina.Make(0,now)<0&&stamina.s.energy==2,"cooldown blocks production independently");
stamina.s.dayMade=30;stamina.s.dayMerges=15;stamina.s.dayCount=5;
Check(stamina.ClaimCrate(now)&&stamina.ClaimCrate(now)&&!stamina.ClaimCrate(now)&&stamina.s.energy==32&&stamina.s.gems==32,"gold chest cap");
stamina.s.stock[7]=0;stamina.s.ready[7]=now+30;
var alerts=stamina.Reminders(now,15).ToArray();
Check(alerts.Length==4&&alerts.Contains((now+45,1))&&alerts.Contains((now+68*stamina.EnergyInterval,0)),"actual deadlines and no locked reminders");
Check(!stamina.Reminders(now,0).Any()&&stamina.Reminders(now,2).Single().kind==1,"reminder controls");
Check(DateTimeOffset.FromUnixTimeSeconds(alerts.Single(x=>x.kind==10).time).DayOfWeek==DayOfWeek.Monday,"weekly reminder");
stamina.Tick(now+86400);
Check(stamina.s.dayMade==0&&stamina.s.dayMerges==0&&stamina.s.crateTier==0&&!stamina.ClaimCrate(now+86400),"daily reset");
Check(!stamina.Reminders(now+86400,3).Any(),"no stale reminders");
var rewards=new Game(r,now);rewards.Tick(now);
var rng=new Random(51);
var slots=new System.Collections.Generic.HashSet<int>();
for(int d=0;d<120;d++){
 long today=now+86400L*d;
 Check(rewards.Spin(today,rng)&&!rewards.Spin(today,rng),"one spin per day");
 slots.Add(rewards.s.spinSlot);
}
Check(slots.Count==8&&rewards.Relics==8&&rewards.Coins(0)==58,"all sectors and relic collection");
int diamonds=rewards.s.gems;
Check(rewards.NewRare()==-1&&rewards.s.gems==diamonds+5,"full collection fallback");
var levels=new Game(r,now);levels.Tick(now);
Check(levels.Level==1&&levels.Due==0&&!levels.ClaimLevels(),"starting level");
for(int level=2;level<=100;level++){
 levels.s.xp=Game.Threshold(level)-1;
 Check(levels.Level==level-1,"level boundary");
 levels.s.xp++;Check(levels.Level==level,"level reached");
}
Check(levels.Due==99&&levels.ClaimLevels()&&levels.s.gold==4460&&levels.s.gems==90&&levels.s.energy==595&&levels.s.reserve==0&&!levels.ClaimLevels(),"retroactive level loot once");
var weekly=new Game(r,now);weekly.Tick(now);
weekly.s.weekMade=weekly.s.weekMerges=weekly.s.weekOrders=70;
for(int m=0;m<4;m++)weekly.s.festivals[m]=FestivalRun.Create(m,weekly.s.week,1);
for(int i=0;i<4;i++)Check(weekly.ClaimWeekly(i,now)&&!weekly.ClaimWeekly(i,now),"weekly reward once");
weekly.Tick(now+86400*7);
Check(weekly.s.weekClaims==0&&weekly.Relics==1&&Enumerable.Range(0,4).All(i=>weekly.WeeklyValue(i)==0),"weekly reset preserves relics");
var backupDir=Directory.CreateTempSubdirectory();
try{
 var store=new Saves(backupDir.FullName,a=>JsonSerializer.Serialize(a,o),j=>JsonSerializer.Deserialize<State>(j,o));
 store.Save(levels);
 var bin=store.Export(rewards);
 var next=store.Preview(r,bin,now);
 Check(next.Relics==8&&next.s.spinDay==rewards.s.spinDay&&next.s.board.SequenceEqual(rewards.s.board),"backup round trip");
 bool oversize=false;
 try{store.Preview(r,new byte[Saves.Limit+1],now);}catch(InvalidDataException){oversize=true;}
 Check(oversize,"oversize save rejected");
 bin[bin.Length-1]^=1;bool refused=false;
 try{store.Preview(r,bin,now);}catch(InvalidDataException){refused=true;}
 Check(refused&&store.Load(g)&&g.Level==100,"damaged save rejected without overwrite");
 store.Restore(levels,next);
 Check(store.Load(g)&&g.Relics==8&&store.Previous(r,now).Level==100,"restore keeps previous game");
 var live=new Game(r,WorkshopUI.Now);live.Tick(WorkshopUI.Now);live.s.tutorial=-1;
 store.Save(live);var ui=new WorkshopUI(r,store,null);
 var probe=new DrawingProbe();
 void Press(float x,float y){ui.Down(x,y);ui.Up(x,y);}
 Press(600,1201);Press(245,136);ui.Update(1);Press(354,975);ui.Draw(probe);
 Check(!ui.game.SpinReady&&store.Load(g)&&!g.SpinReady,"spin saved before animation");
 ui.Update(4.1f);ui.Draw(probe);ui.Update(8);
 Press(428,138);ui.game.s.weekMerges=100;Press(550,479);ui.Update(8.7f);ui.Draw(probe);
 Check(ui.game.WeeklyDone(1),"weekly claim UI");
 ui.Update(12);Press(550,138);ui.game.s.rareMask=255;ui.Draw(probe);
 Check(ui.game.Relics==8,"draw all relics");
 Press(102,138);ui.game.s.dayMade=10;ui.game.s.dayMerges=10;Press(314,1050);
 ui.Update(12.8f);ui.Draw(probe);Press(314,1050);
 Check(ui.game.s.crateTier==1,"animated chest single claim");
 ui.Update(18);Press(74,1195);Press(80,1133);ui.Draw(probe);
 int beforeHelp=ui.game.s.energy;Press(496,140);ui.Draw(probe);Press(300,877);
 Check(ui.game.s.energy==beforeHelp&&ui.game.s.machineXP[0]==0,"combo guide blocks production");
 Press(350,1090);Press(300,880);ui.Draw(probe);
 Check(ui.game.s.machineXP[0]==1&&store.Load(g)&&g.s.machineXP[0]==1,"machine XP saved on production");
 ui.game.s.blueprints=1;Press(512,986);ui.Update(18.9f);ui.Draw(probe);
 Check(store.Load(g)&&g.s.stationLevels[0]==2&&g.s.blueprints==0,"blueprint saved before effect");
 ui.Update(23);ui.game.s.machineXP[0]=23;Press(300,880);ui.Update(23.8f);ui.Draw(probe);
 Check(store.Load(g)&&g.s.stationLevels[0]==3&&g.s.machineXP[0]==0,"automatic promotion animation");
 ui.Update(28);ui.game.s.campus=7;ui.game.SyncWorkshop();
 for(int lang=0;lang<3;lang++){
  ui.game.s.language=lang;
  for(int l=1;l<=12;l++){Array.Fill(ui.game.s.stationLevels,l);ui.Draw(probe);}
  Press(490,140);ui.Draw(probe);Press(350,1085);
 }
}finally{backupDir.Delete(true);}
{
 var m=new Game(r,now);var z=m.s;
 z.energy=3000;
 for(int level=1;level<=12;level++){
  int max=0,steps=level==12?30:Game.RequiredXP(level);
  for(int n=0;n<steps;n++){
   long t=now+(3000-z.energy)*60L;
   m.Tick(t);int expected=m.NextTier(0),idx=m.Make(0,t);
   if(idx<0||Catalog.Tier(z.board[idx])!=expected||z.quality[idx]<0||z.quality[idx]>6)throw new Exception("production preview");
   max=Math.Max(max,expected);m.Sell(idx);
  }
  Check(max==Game.MaxOutput(level)&&z.stationLevels[0]==Math.Min(12,level+1)&&m.Valid(z),"machine progression "+level);
 }
 Check(!m.ImproveStation(0)&&m.Capacity(0)==r.charges+22&&m.Recharge(0)==r.cooldown-33,"level cap and bonuses");
 m=new Game(r,now);z=m.s;
 z.energy=0;Check(m.Make(0,now)<0&&z.machineXP[0]==0,"no XP on failed craft");
 z.energy=100;m.Make(0,now);int cost=m.UpgradePrice(0);
 Check(cost<80&&m.ImproveStation(0)&&z.gold==500-cost&&z.machineXP[0]==0,"XP reduces upgrade cost");
 Check(Game.Grade(9999)==0&&Game.Grade(525)==1&&Game.Grade(125)==2&&Game.Grade(25)==3&&Game.Grade(5)==4&&Game.Grade(1)==5&&Game.Grade(0)==6,"rarity boundaries");
 m=new Game(r,now);z=m.s;z.quality[1]=2;z.quality[2]=2;
 Check(m.Move(1,2)&&z.quality[2]==3&&z.quality[1]==0&&m.Move(2,4)&&z.quality[4]==3,"quality upgrade and swap");
 Check(m.Store(4)&&z.storedQuality[0]==3&&z.quality[4]==0,"quality in storage");
 int idx2=m.Take(0);Check(z.quality[idx2]==3&&m.Sell(idx2)&&z.gold==503,"quality sale");
 m.Undo();Check(z.quality[idx2]==3&&z.gold==500&&m.Valid(z),"undo quality sale");
 m=new Game(r,now);z=m.s;m.Move(4,5);int[] ids=m.Match();
 foreach(int i in ids)z.quality[i]=4;
 int sum=m.OrderValue(m.Order,ids);
 Check(sum==100&&m.Deliver()&&z.gold==600&&ids.All(i=>z.quality[i]==0)&&m.Valid(z),"order shows exact premium");
 m=new Game(r,now);z=m.s;
 for(int n=1;n<=30;n++){
  z.board[1]=z.board[2]=1;
  if(!m.Move(1,2)||z.combo!=n%30)throw new Exception("combo");
  if(n==15)Check(z.board[1]==2&&z.board[2]==2,"bonus item in freed slot");
 }
 Check(z.energy==117&&z.gold==545&&z.gems==31&&z.blueprints==1,"full combo rewards");
 Check(!m.UsePlan(7)&&m.UsePlan(0)&&z.stationLevels[0]==2&&!m.UsePlan(0),"single use blueprint");
 var tmp=Directory.CreateTempSubdirectory();
 try{
  var file=new Saves(tmp.FullName,a=>JsonSerializer.Serialize(a,o),j=>JsonSerializer.Deserialize<State>(j,o));
  z.version=6;z.machineXP=z.quality=z.storedQuality=null;z.stationLevels[0]=5;
  var oldBytes=file.Export(m);file.Save(m);var v7=new Game(r,now);
  Check(file.Load(v7)&&v7.s.version==8&&v7.s.stationLevels[0]==5&&v7.Valid(v7.s),"v6 local save migration");
  m=file.Preview(r,oldBytes,now);z=m.s;
  Check(z.version==8&&z.quality.Length==63&&z.stationLevels[0]==5&&z.gold==545,"v6 file import");
  z.quality[2]=6;z.combo=29;z.machineXP[0]=16;z.blueprints=1;m.Store(2);
  var copy=file.Preview(r,file.Export(m),now);
  Check(copy.s.storedQuality[0]==6&&copy.s.combo==29&&copy.s.machineXP[0]==16&&copy.s.blueprints==1,"v7 round trip");
  z.quality[0]=2;Check(!m.Valid(z),"reject quality on machine");
  z.quality[0]=0;z.machineXP[0]=999;Check(!m.Valid(z),"reject bad XP");
 }finally{tmp.Delete(true);}
}
{
 var kit=new Game(r,now);var state=kit.s;
 bool Use(Tool t,int i=-1)=>kit.UseTool(t,i,now);
 Check(state.tools.Length==10&&state.tools.All(v=>v==1),"starter toolbox");
 Check(!Use(Tool.Split,1)&&!Use(Tool.Chip,0)&&!Use(Tool.Clone,-1)&&!Use((Tool)10)&&state.tools.All(v=>v==1),"invalid targets are free");
 state.quality[8]=3;int free=kit.Empty();
 Check(Use(Tool.Split,8)&&state.board[8]==1&&state.quality[8]==3&&state.board[free]==1&&state.quality[free]==0,"split keeps one premium");
 free=kit.Empty();Check(Use(Tool.Clone,8)&&state.board[free]==1&&state.quality[free]==3&&!Use(Tool.Clone,8),"clone exact and spend once");
 state.board[8]=Catalog.ID(0,5);
 Check(!Use(Tool.Joker,8)&&Use(Tool.Joker,1)&&state.board[1]==2,"joker limit");
 Check(Use(Tool.Super,8)&&Catalog.Tier(state.board[8])==7&&state.quality[8]==3&&kit.Found(state.board[8]),"super joker discovery");
 Check(Use(Tool.Chip,8)&&Catalog.Tier(state.board[8])==8&&state.merges==0,"chip preserves combo");
 Check(Use(Tool.Capsule,8)&&state.capsuleGrade==3&&state.board[8]==0&&state.quality[8]==0&&kit.Valid(state),"store in capsule");
 int[] Inventory()=>Enumerable.Range(0,state.open).Select(i=>10*state.board[i]+state.quality[i]).OrderBy(i=>i).ToArray();
 var inventory=Inventory();
 Check(Use(Tool.Magnet)&&state.board[0]==13&&Inventory().SequenceEqual(inventory),"magnet conservative");
 state.tools[(int)Tool.Magnet]=1;Check(!Use(Tool.Magnet)&&state.tools[(int)Tool.Magnet]==1,"already sorted");
 Check(!Use(Tool.Boost)&&state.tools[(int)Tool.Boost]==1,"no idle boost");
 state.stock[0]=0;state.ready[0]=now+30;
 Check(Use(Tool.Boost)&&state.stock[0]==kit.Capacity(0)&&state.ready[0]==0,"boost active station");
 Check(Use(Tool.Battery)&&state.energy==125,"battery over cap");
 state.energy=0;Check(Use(Tool.Freeze)&&kit.Make(7,now)<0&&state.freeCrafts==5,"freeze has no failed drain");
 var toolFolder=Directory.CreateTempSubdirectory();
 try{
  var saves=new Saves(toolFolder.FullName,a=>JsonSerializer.Serialize(a,o),j=>JsonSerializer.Deserialize<State>(j,o));
  saves.Save(kit);var restored=new Game(r,now);
  Check(saves.Load(restored)&&restored.s.freeCrafts==5&&restored.s.capsuleGrade==3&&state.tools.SequenceEqual(restored.s.tools),"v8 tool save");
  kit=saves.Preview(r,saves.Export(kit),now);state=kit.s;
  int i=kit.TakeCapsule();Check(Catalog.Tier(state.board[i])==8&&state.quality[i]==3&&kit.TakeCapsule()<0,"capsule export and retrieve");
  for(int n=0;n<5;n++)Check(kit.Make(0,now)>=0&&state.energy==0,"free craft");
  Check(kit.Make(0,now)<0&&state.freeCrafts==0,"freeze expires at five");
  state.dayMade=30;state.dayMerges=15;state.dayCount=5;
  Check(kit.ClaimCrate(now)&&state.tools[0]==1&&state.toolDrop==1,"daily tool");
  state.combo=19;state.board[1]=state.board[2]=1;
  Check(kit.Move(1,2)&&state.tools[1]==1&&state.toolDrop==2,"combo tool");
  state.tools[0]=-1;Check(!kit.Valid(state),"negative count rejected");
  state.version=7;state.tools=null;state.tutorial=-1;state.stationLevels[0]=10;state.combo=23;
  var migrated=saves.Preview(r,saves.Export(kit),now);
  Check(migrated.s.version==8&&migrated.s.stationLevels[0]==10&&migrated.s.combo==23&&migrated.s.tools.All(x=>x==1),"v7 tool migration");
  var live=new Game(r,WorkshopUI.Now);live.s.tutorial=-1;saves.Save(live);
  var ui=new WorkshopUI(r,saves,null);var canvas=new DrawingProbe();
  void TapTool(int x,int y){ui.Down(x,y);ui.Up(x,y);ui.Draw(canvas);}
  TapTool(233,1130);
  for(int lang=0;lang<3;lang++){
   ui.game.s.language=lang;
   for(int k=0;k<10;k++)TapTool(139+k%2*325,285+k/2*118);
  }
  TapTool(475,289);TapTool(550,1050);TapTool(62,280);TapTool(499,1156);
  Check(ui.game.s.tools[1]==1&&ui.game.s.energy==100,"blocked tool tap does not craft");
  TapTool(151,290);TapTool(499,1156);
  Check(saves.Load(kit)&&kit.s.tools[1]==0&&kit.s.board[3]==1,"target tool UI commits");
  TapTool(195,1132);TapTool(122,749);TapTool(510,1042);
  Check(ui.game.s.energy==125&&ui.game.s.tools[8]==0,"battery UI");
 }finally{toolFolder.Delete(true);}
 var full=new Game(r,now);
 for(int i=1;i<full.s.open;i++)full.s.board[i]=2;
 Check(!full.UseTool(Tool.Clone,1,now)&&!full.UseTool(Tool.Split,1,now)&&full.s.tools.All(v=>v==1),"full board no loss");
 Check(full.UseTool(Tool.Capsule,1,now)&&full.Make(0,now)==1&&full.TakeCapsule()<0&&full.s.capsule==2,"full board capsule safe");
}
var gate=new UpdateGate(11,0);
Check(gate.Blocked&&gate.Checking,"checking blocks taps");
gate.Finish();Check(!gate.Blocked,"unknown version permits offline play without known update");
gate.Begin();gate.Finish(11);Check(!gate.Blocked,"same version");
gate.Begin();gate.Finish(10);Check(!gate.Blocked,"older Play release");
gate.Begin();gate.Finish(12);Check(gate.Blocked&&!gate.Checking&&gate.Required==12,"required update blocks game");
gate.Begin();gate.Finish();Check(gate.Blocked,"cancelled update or timeout remains locked");
gate=new UpdateGate(11,gate.Required);gate.Finish();Check(gate.Blocked,"restart offline cannot bypass update");
gate=new UpdateGate(12,gate.Required);gate.Finish();Check(!gate.Blocked,"installed update unlocks game");
var walletProbe=new DrawingProbe();
Wallet.Label(walletProbe,"+20 ⚡  +40 ●  +3 ◆",350,50,22,0xffffff);
Check(walletProbe.lines>0&&walletProbe.boxes>0&&!walletProbe.hasGlyph,"currency and stamina use drawn symbols");
Console.WriteLine(count+" checks passed");

class DrawingProbe:Surface {
 public int boxes,lines;public bool hasGlyph;
 public System.Collections.Generic.HashSet<int> icons=new();
 public void Box(float x,float y,float w,float h,int c,float r){boxes++;}
 public void Line(float x,float y,float a,float b,float w,int c){lines++;}
 public void Text(string t,float x,float y,float size,int c){hasGlyph|=t.Contains("⚡")||t.Contains("●")||t.Contains("◆");}
 public void BeginMap(){}
 public void EndMap(){}
 public void Icon(int id,float x,float y,float size){if(id<1||id>112)throw new Exception("Invalid icon");icons.Add(id);}
}
