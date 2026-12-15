using System;
using System.Linq;
namespace TechEmpire {
public interface Surface {
 void Line(float x,float y,float endX,float endY,float width,int color);
 void BeginMap();
 void EndMap();
 void Box(float x,float y,float w,float h,int color,float radius);
 void Text(string value,float x,float y,float size,int color);
 void Icon(int id,float x,float y,float size);
}
public partial class WorkshopUI {
 public Game game;public Saves saves;public Action buzz;
 public static long Now=>DateTimeOffset.UtcNow.ToUnixTimeSeconds();
 State S=>game.s;Rules R=>game.r;
 const int ink=0x102344,white=0xffffff,mint=0x52edc3,gold=0xffcc53,light=0xb6d5f4,blue=0x234374;
 int selected=-1,down=-1,flash=-1,page;float x,y,startX,startY,until,clock,toastEnd;
 bool dragging,failed,orderMoved;string toast="";
 string L(string hu,string en,string de)=>S.language==0?hu:S.language==1?en:de;
 string Name(int id)=>id>14?Catalog.Label(id,S.language):L("Patchkábel|Gyors kábel|Kábeldob|Optikai köteg|Mini router|Wi-Fi router|Duó router|Nova router|Retro PC|Irodai PC|Gamer PC|Szervertorony|Hálózati láda|PC-láda","Patch cable|Fast cable|Cable reel|Fiber bundle|Mini router|Wi-Fi router|Duo router|Nova router|Retro PC|Office PC|Gaming PC|Server tower|Network kit|PC kit","Patchkabel|Datenkabel|Kabelrolle|Glasfaser|Mini-Router|WLAN-Router|Duo-Router|Nova-Router|Retro-PC|Büro-PC|Gaming-PC|Server|Netzwerkkiste|PC-Kiste").Split('|')[id-1];
 public WorkshopUI(Rules rules,Saves storage,Action vibrate){
 game=new Game(rules,Now);saves=storage;buzz=vibrate;bool loaded=saves.Load(game);game.Tick(Now);SortOrders();InitGuide(loaded);lastLevel=game.Level;Save();
 }
 public void Save(){if(practice!=null)return;
  try{saves.Save(game);failed=false;}catch(Exception error){
   failed=true;
#if ANDROID
   Android.Util.Log.Error("MergeIT",error.GetType().Name+" saving workshop");
#else
   System.Diagnostics.Debug.WriteLine(error);
#endif
  }}
 public void Update(float t){clock=t;RewardUpdate();if(!scrolling)offset+=(target-offset)*.28f;int week=S.week;if(game.Tick(Now))Save();if(S.week!=week&&(page==9||page==10)){page=9;Cancel();}}
 void Info(string msg){toast=msg;toastEnd=clock+2.2f;}
 void Done(int i=-1,string clip="tap"){SortOrders();Sound(clip);
 if(game.Level>lastLevel&&!Guiding)Celebrate(L("Szintlépés","Level up","Neue Stufe")+"  "+game.Level,L("Jutalom  ›  Heti és XP","Rewards  ›  Week & XP","Prämien  ›  Woche & XP"),mint,76);
 lastLevel=game.Level;selected=i;flash=i;until=clock+.38f;if(!Guiding)Save();if(S.vibration)buzz?.Invoke();}
 float Cell=>Math.Min(658f/R.columns,846f/R.rows);
 float Left=>(700-R.columns*Cell)/2;
 int Hit(float a,float b)=>a<Left||a>=700-Left||b<246||b>=246+Cell*R.rows?-1:(int)((b-246)/Cell)*R.columns+(int)((a-Left)/Cell);
 void GameDown(float a,float b){if(toolsOpen){startX=a;startY=b;return;}volumeDrag=page==3&&a>=144&&a<=555?(b>=349&&b<=442?0:b>=618&&b<=711?1:-1):-1;StartMap(a,b);festivalStart=page==10?FestivalHit(a,b):-1;orderMoved=false;scrolling=page==0&&b>=88&&b<=233;origin=offset;x=startX=a;y=startY=b;dragging=false;down=page==0&&helpItem<0?Hit(a,b):-1;if(down>=S.open||down>=0&&S.board[down]==0)down=-1;}
 void GameDrag(float a,float b){if(toolsOpen)return;x=a;y=b;if(volumeDrag>=0){VolumeAt(a);return;}if(mapDrag){PanMap(a,b);return;}if(scrolling&&Math.Abs(a-startX)+Math.Abs(b-startY)>16)orderMoved=true;if(scrolling)offset=Math.Max(0,Math.Min(6*334,origin+startX-a));if(down>=0&&Math.Abs(a-startX)+Math.Abs(b-startY)>14)dragging=true;}
 public void Cancel(){pressedAlert=-1;guideTouch=false;volumeDrag=-1;festivalStart=-1;mapDrag=false;scrolling=false;dragging=false;down=-1;}
 void GameUp(float a,float b){
 if(toolsOpen){if(Math.Abs(a-startX)+Math.Abs(b-startY)<30)ToolsTap(a,b);return;}
 GameDrag(a,b);
 if(volumeDrag>=0){if(volumeDrag==1)Sound("tap");Cancel();Save();return;}
 if(page==10&&startY>=93&&startY<1174){FestivalUp(a,b);Cancel();return;}
 if(mapDrag&&mapMoved){Cancel();return;}
 if(scrolling){
 float dx=startX-a;
 target=(float)Math.Max(0,Math.Min(6,Math.Round((offset+(Math.Abs(dx)>35?Math.Sign(dx)*120:0))/334f)))*334f;
 Cancel();
 if(!orderMoved&&a>=16&&a<684){
 float local=a-16+offset;int chosen=(int)(local/334);
 if(chosen>=0&&chosen<8&&local-334*chosen<326)OrderTap(ClientAt(chosen),local-334*chosen,b);
 }else helpItem=-1;
 return;}
 int from=down;bool moved=dragging;Cancel();
 if(moved){int j=Hit(a,b);bool merged=j>=0&&Game.Pair(S.board[from],S.board[j]);if(game.Move(from,j)){Done(j,merged?"merge":"tap");if(merged)AfterMerge(j);}return;}
 if(Math.Abs(a-startX)+Math.Abs(b-startY)>30)return;
 if(page==0&&helpItem>=0&&b<1174){
 if(helpItem==0&&b>=340&&b<610&&a>=55&&a<=645){
 int row=(int)((b-340)/90);var req=game.Items(customer);
 if(row<req.Length){helpItem=req[row];return;}}
 helpItem=-1;return;}
 if(b>=1174&&b<=1230&&a>=20&&a<680){
 helpItem=-1;rewardTab=0;page=new[]{0,8,1,2,5}[(int)((a-20)/132)];selected=-1;return;}
 if(b>10&&b<82&&a>=10&&a<265){if(page!=3)settingsReturn=page;page=3;return;}
 if(b>=12&&b<=80&&a>=274&&a<=422){ExplainStamina();return;}
 if(page==11){StationTap(a,b);return;}
 if(page>=4){CampaignTap(a,b);return;}
 if(page==1){
 if(S.capsule!=0&&a>=50&&a<=650&&b>=670&&b<=784){
  int slot=game.TakeCapsule();if(slot>=0){page=0;Done(slot);}else Info(Full());return;
 }
 int k=Grid(a,b);if(k>=0&&k<S.bag.Length&&S.bag[k]!=0){
 int dest=game.Take(k);if(dest>=0){page=0;Done(dest);}else Info(Full());}return;}
 if(page==2){
  if(b>=281&&b<=357){if(a<=120||a>=580){do{albumFamily=(albumFamily+(a<=120?19:1))%20;}while(!game.Available(albumFamily));}}
  else if(b>=1085&&b<=1154){page=5;rewardTab=3;}
  else if(b>=990&&b<=1072&&S.campus<7)page=4;
  else if(b>=420&&b<764&&a>=24&&a<676){int tier=(int)((b-420)/172)*5+(int)((a-24)/131)+1;int id=Catalog.ID(albumFamily,tier);if(game.Found(id))Info(Name(id));}
  return;
 }
 if(page==3){SettingsTap(a,b);return;}
 if(b>=1104&&b<=1164){
 if(a<160){evolutionHelp=false;page=11;return;}
 if(a>=165&&a<=((selected>=0&&Catalog.Item(S.board[selected]))?222:308)&&!Guiding){
  toolsOpen=true;toolSlot=-1;picking=false;toastEnd=0;burstText=null;return;
 }
 if(game.CrateReady&&game.undo<0&&a>=160&&(selected<0||!Catalog.Item(S.board[selected]))){rewardTab=0;page=5;return;}
 if(game.undo>=0&&a>=420){game.Undo();Done();return;}
 if(selected>=0&&Catalog.Item(S.board[selected])){
 if(a>=553){if(game.Sell(selected))Done();}
 else if(a>=426){if(game.Store(selected))Done();else Info(L("A raktár megtelt.","Storage full.","Lager voll."));}}
 return;}
 int i=Hit(a,b);if(i<0)return;
 if(i>=S.open){Info(L("Megrendeléssel nyitható.","Deliver to unlock.","Auftrag schaltet frei."));return;}
 int v=S.board[i];selected=v==0?-1:i;
 if(v>=13&&v<=20){station=v-13;int oldLevel=S.stationLevels[station],j=game.Produce(i,Now);if(j>=0)AfterMake(station,j,oldLevel);else Info(game.Empty()<0?Full():S.energy<game.CraftCost?StaminaHelp():L("Újratöltés…","Recharging…","Lädt…"));}
 }
 string Full()=>L("Megtelt a tábla. Vonj össze két tárgyat!","Board full. Merge a pair!","Feld voll. Verbinde zwei Teile!");
 int Grid(float a,float b)=>a<30||a>=670||b<310||b>=790?-1:(int)((b-310)/160)*4+(int)((a-30)/160);
 Surface p;
 void B(float a,float b,float w,float h,int c,float rad=18)=>p.Box(a,b,w,h,c,rad);
 void T(string t,float a,float b,float z=23,int c=white)=>Wallet.Label(p,t,a,b,z,c);
 void I(int id,float a,float b,float size)=>p.Icon(id,a,b,size);
 void Button(string t,float a,float b,float w,float h,int c,int fg=ink){B(a,b+5,w,h,0x0b1934);B(a,b,w,h,c);T(t,a+w/2,b+h/2,22,fg);}
 public void Draw(Surface surface){DrawScene(surface);if(AlertsOpen)DrawAlerts();else if(Guiding)DrawGuide();else if(celebrating)DrawLoot();}
 public void DrawScene(Surface surface){
 p=surface;B(0,0,700,1240,ink,0);
 B(10,12,249,66,blue);I(15,47,45,63);T("MergeIT",153,31,24,mint);T(L("Beállítások","Settings","Optionen")+"  ›",155,58,22,white);
 B(274,16,148,60,blue);Wallet.Mark(p,true,295,37,30);T(S.energy+" / "+R.capacity,361,37,S.energy>99999?11:S.energy>999?16:21,white);
 long left=Math.Max(0,S.tick+game.EnergyInterval-Now);
 T(S.freeCrafts>0?L("Ingyen ×","Free ×","Gratis ×")+S.freeCrafts:S.energy>=R.capacity?L("Állóképesség","Stamina","Ausdauer"):"+"+1+"   "+left/60+":"+(left%60).ToString("00"),348,62,15,light);
 B(432,16,125,60,blue);B(567,16,110,60,blue);Wallet.Mark(p,false,455,46,35);T(S.gold.ToString(),513,46,S.gold>999999?12:S.gold>99999?18:23,gold);Wallet.Gem(p,591,46,37);T(S.gems.ToString(),641,46,S.gems>99999?12:S.gems>999?19:24,0xf2bcff);
 if(page==11)StationView();else if(page>=9)DrawFestival();else if(page==0)Board();else if(page>=4)CampaignDraw();else Panel();
 string[] tabs={L("Műhely","Workshop","Werkstatt"),L("Központ","Campus","Campus"),L("Raktár","Storage","Lager"),L("Album","Album","Album"),L("Jutalom","Rewards","Prämien")};
 int[] pages={0,4,1,2,5};
 for(int i=0;i<5;i++){bool active=pages[i]==page||i==1&&page>=7&&page<=10||i==0&&page==11;B(20+i*132,1174,126,55,active?mint:blue);T(tabs[i],83+i*132,1201,20,active?ink:light);}
 if(game.CanBuild||Enumerable.Range(2,3).Any(k=>!game.Claimed(k)&&game.Progress(k)>=Game.Goals[k]))B(260,1170,15,15,gold,8);
 if(game.SpinReady||game.Due>0||Enumerable.Range(0,4).Any(game.WeeklyReady)||game.CrateReady||!game.Claimed(0)||!game.Claimed(1)&&S.dayCount>=3)B(657,1170,15,15,gold,8);
 if(clock<toastEnd||failed){float ty=page==4?825:page==8?770:page==11?104:page>=9?870:1010;B(30,ty,640,68,ink);T(failed?L("Mentési hiba","Save failed","Speicherfehler"):toast,350,ty+34,24,gold);}
 if(page==0&&helpItem>=0)DrawHelp();
 if(toolsOpen)DrawTools();
 if(dragging&&down>=0){ItemArt(S.board[down],x,y-30,122);Stamp(S.quality[down],x+47,y-77);}
 }
 void Board(){
 Orders();
 B(13,238,674,862,0x375681,23);
 float c=Cell;
 for(int i=0;i<S.board.Length;i++){
 float a=Left+i%R.columns*c,b=246+i/R.columns*c;int v=S.board[i];
 bool pair=selected>=0&&i!=selected&&Game.Pair(v,S.board[selected])&&game.Available(Catalog.Family(v));
 if(i==selected||pair)B(a,b,c,c,pair?mint:gold,16);
 B(a+4,b+4,c-8,c-8,i>=S.open?blue:pair?0xafffea:(i%R.columns+i/R.columns)%2==0?0xc1dbef:0xd9ecfa,14);
 if(i>=S.open){T("+"+(i-S.open+1),a+c/2,b+c/2,22,light);continue;}
 if(v==0||dragging&&down==i)continue;
 float z=c*.86f;if(i==flash&&clock<until)z+=18*(float)Math.Sin((until-clock)*8);
 if(v>=13&&v<=20){
  int machine=v-13,lv=S.stationLevels[machine];
  MachineArt(machine,a+c/2,b+c*.425f,z*.86f);
  B(a+4,b+4,29,25,ink,9);T(""+lv,a+18,b+16,16,Accent(lv));
  B(a+10,b+c-10,c-20,6,blue,3);
  B(a+10,b+c-10,(c-20)*(lv==12?1f:(float)S.machineXP[machine]/Game.RequiredXP(lv)),6,Accent(lv),3);
 }else{
  ItemArt(v,a+c/2,b+c/2,z);Stamp(S.quality[i],a+c-18,b+18);
 }
 if(v>=13&&v<=20){int g=v-13;B(a+7,b+c-34,c-14,23,ink,10);T(S.stock[g]>0?"× "+S.stock[g]:Math.Max(0,S.ready[g]-Now)+" s",a+c/2,b+c-23,17,mint);}
 else{B(a+5,b+c-29,25,24,ink,10);T(""+Catalog.Tier(v),a+17,b+c-17,16,white);}
 }
 DrawBurst();
 Button(L("Gépek","Machines","Geräte"),16,1106,141,54,mint);
 bool compact=selected>=0&&Catalog.Item(S.board[selected]);
 if(compact)ToolIcon((int)Tool.Chip,194,1132);
 else Button(L("Eszközök","Tools","Werkzeug"),165,1106,143,54,0x9271ed,white);
 if(game.undo>=0)Button(L("Visszavonás","Undo","Rückgängig"),420,1106,255,54,gold);
 else if(selected>=0&&Catalog.Item(S.board[selected])){
  int q=S.quality[selected];
  T(Name(S.board[selected]),322,q==0?1134:1120,15);
  if(q>0)T(qualityNames[S.language][q]+"  +"+Game.Premium(q)+"%",322,1146,15,colors[q]);
  Button(L("Elrak","Store","Lagern"),426,1106,118,54,mint);
  Button(L("Elad","Sell","Verkauf"),553,1106,125,54,gold);
 }else if(game.CrateReady)Button(L("Láda","Chest","Kiste")+"   +"+game.ChestEnergy+" ⚡   ›",316,1106,368,54,gold);
 else T(game.Empty()<0?L("Megtelt a tábla","Board full","Feld voll"):MissionHint(),496,1134,17,light);
 }
 void Panel(){
 if(page==3){Settings();return;}
 T(page==1?L("Raktár","Storage","Lager"):page==2?L("Gyűjtemény","Collection","Sammlung"):L("Beállítások","Settings","Optionen"),350,165,42,mint);
 T(S.xp+" XP    /    "+S.done+" "+L("rendelés","orders","Aufträge"),350,236,26,light);
 if(page==2){Album();return;}
 for(int i=0;i<S.bag.Length;i++){
 float a=30+i%4*160,b=310+i/4*160;B(a+5,b+5,150,150,blue);
 if(S.bag[i]>0){ItemArt(S.bag[i],a+80,b+80,126);Stamp(S.storedQuality[i],a+130,b+27);}}
 if(S.capsule!=0){
  B(50,670,600,114,blue,21);ItemArt(S.capsule,120,727,92);Stamp(S.capsuleGrade,155,694);
  T(ToolLabel((int)Tool.Capsule),320,727,24,mint);
  Button(L("Kivétel","Take","Entnehmen"),451,695,180,60,mint);
 }
 T(L("Érintsd meg a tárgyat a kivételhez.","Tap an item to retrieve it.","Antippen, um ein Teil zu holen."),350,855,23,light);
 }
}
}
