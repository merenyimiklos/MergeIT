using System;
using System.Linq;
namespace TechEmpire {
public interface Surface {
 void Box(float x,float y,float w,float h,int color,float radius);
 void Text(string value,float x,float y,float size,int color);
 void Icon(int id,float x,float y,float size);
}
public class WorkshopUI {
 public Game game;public Saves saves;public Action buzz;
 public static long Now=>DateTimeOffset.UtcNow.ToUnixTimeSeconds();
 State S=>game.s;Rules R=>game.r;
 const int ink=0x102344,white=0xffffff,mint=0x52edc3,gold=0xffcc53,light=0xb6d5f4,blue=0x234374;
 int selected=-1,down=-1,flash=-1,page;float x,y,startX,startY,until,clock,toastEnd;
 bool dragging,failed;string toast="";
 string L(string hu,string en,string de)=>S.language==0?hu:S.language==1?en:de;
 string Name(int id)=>L("Patchkábel|Gyors kábel|Kábeldob|Optikai köteg|Mini router|Wi-Fi router|Duó router|Nova router|Retro PC|Irodai PC|Gamer PC|Szervertorony|Hálózati láda|PC-láda","Patch cable|Fast cable|Cable reel|Fiber bundle|Mini router|Wi-Fi router|Duo router|Nova router|Retro PC|Office PC|Gaming PC|Server tower|Network kit|PC kit","Patchkabel|Datenkabel|Kabelrolle|Glasfaser|Mini-Router|WLAN-Router|Duo-Router|Nova-Router|Retro-PC|Büro-PC|Gaming-PC|Server|Netzwerkkiste|PC-Kiste").Split('|')[id-1];
 public WorkshopUI(Rules rules,Saves storage,Action vibrate){
 game=new Game(rules,Now);saves=storage;buzz=vibrate;saves.Load(game);game.Tick(Now);Save();
 }
 public void Save(){try{saves.Save(game);failed=false;}catch(Exception){failed=true;}}
 public void Update(float t){clock=t;if(game.Tick(Now))Save();}
 void Info(string msg){toast=msg;toastEnd=clock+2.2f;}
 void Done(int i=-1){selected=i;flash=i;until=clock+.38f;Save();if(S.vibration)buzz?.Invoke();}
 float Cell=>Math.Min(658f/R.columns,846f/R.rows);
 float Left=>(700-R.columns*Cell)/2;
 int Hit(float a,float b)=>a<Left||a>=700-Left||b<246||b>=246+Cell*R.rows?-1:(int)((b-246)/Cell)*R.columns+(int)((a-Left)/Cell);
 public void Down(float a,float b){x=startX=a;y=startY=b;dragging=false;down=page==0?Hit(a,b):-1;if(down>=S.open||down>=0&&S.board[down]==0)down=-1;}
 public void Drag(float a,float b){x=a;y=b;if(down>=0&&Math.Abs(a-startX)+Math.Abs(b-startY)>14)dragging=true;}
 public void Cancel(){dragging=false;down=-1;}
 public void Up(float a,float b){
 Drag(a,b);int from=down;bool moved=dragging;Cancel();
 if(moved){int j=Hit(a,b);if(game.Move(from,j))Done(j);return;}
 if(Math.Abs(a-startX)+Math.Abs(b-startY)>30)return;
 if(b>=1174&&b<=1230&&a>=20&&a<680){
 page=(int)((a-20)/165);selected=-1;return;}
 if(page==1){int k=Grid(a,b);if(k>=0&&k<S.bag.Length&&S.bag[k]!=0){
 int dest=game.Take(k);if(dest>=0){page=0;Done(dest);}else Info(Full());}return;}
 if(page==2){int k=Grid(a,b);if(k>=0&&k<12&&(S.seen&(1<<k))!=0)Info(Name(k+1));return;}
 if(page==3){if(a>=90&&a<=610){if(b>=350&&b<=435)S.language=(S.language+1)%3;else if(b>=475&&b<=560)S.vibration=!S.vibration;Save();}return;}
 if(b>=120&&b<=207&&a>=480&&a<=665){
 int n=game.Order;if(game.Deliver()){Done();Info("+"+R.payouts[n]+"   /   +"+R.experience[n]+" XP");}
 else Info(L("Gyűjtsd össze a hiányzó tárgyakat!","Collect the missing items!","Sammle die fehlenden Teile!"));return;}
 if(b>=1104&&b<=1164){
 if(game.undo>=0&&a>=420){game.Undo();Done();return;}
 if(selected>=0&&S.board[selected]<=12){
 if(a>=516){if(game.Sell(selected))Done();}
 else if(a>=350){if(game.Store(selected))Done();else Info(L("A raktár megtelt.","Storage full.","Lager voll."));}}
 return;}
 int i=Hit(a,b);if(i<0)return;
 if(i>=S.open){Info(L("Megrendeléssel nyitható.","Deliver to unlock.","Auftrag schaltet frei."));return;}
 int v=S.board[i];selected=v==0?-1:i;
 if(v>=13){int j=game.Produce(i,Now);if(j>=0)Done(j);else Info(game.Empty()<0?Full():S.energy<R.cost?L("Elfogyott az energia.","Out of energy.","Energie leer."):L("Újratöltés…","Recharging…","Lädt…"));}
 }
 string Full()=>L("Megtelt a tábla. Vonj össze két tárgyat!","Board full. Merge a pair!","Feld voll. Verbinde zwei Teile!");
 int Grid(float a,float b)=>a<30||a>=670||b<310||b>=790?-1:(int)((b-310)/160)*4+(int)((a-30)/160);
 Surface p;
 void B(float a,float b,float w,float h,int c,float rad=18)=>p.Box(a,b,w,h,c,rad);
 void T(string t,float a,float b,float z=23,int c=white)=>p.Text(t,a,b,z,c);
 void I(int id,float a,float b,float size)=>p.Icon(id,a,b,size);
 void Button(string t,float a,float b,float w,float h,int c,int fg=ink){B(a,b+5,w,h,0x0b1934);B(a,b,w,h,c);T(t,a+w/2,b+h/2,22,fg);}
 public void Draw(Surface surface){
 p=surface;B(0,0,700,1240,ink,0);
 I(15,48,45+3*(float)Math.Sin(clock*3),76);T("IT MERGE",166,31,34,mint);T("TECH EMPIRE",166,63,18,light);
 B(274,16,148,60,blue);T(S.energy+" / "+R.capacity,348,37,23,gold);
 long left=Math.Max(0,S.tick+R.seconds-Now);
 T(S.energy==R.capacity?L("ENERGIA","ENERGY","ENERGIE"):"+"+1+"   "+left/60+":"+(left%60).ToString("00"),348,62,15,light);
 B(432,16,125,60,blue);B(567,16,110,60,blue);T("● "+S.gold,494,46,24,gold);T("◆ "+S.gems,622,46,24,0xe2aaff);
 if(page==0)Board();else Panel();
 string[] tabs={L("Műhely","Workshop","Werkstatt"),L("Raktár","Storage","Lager"),L("Gyűjtemény","Collection","Sammlung"),L("Beállítás","Settings","Optionen")};
 for(int i=0;i<4;i++)Button(tabs[i],20+i*165,1174,158,53,i==page?mint:blue,i==page?ink:light);
 if(clock<toastEnd||failed){B(30,1010,640,68,ink);T(failed?L("Mentési hiba","Save failed","Speicherfehler"):toast,350,1044,24,gold);}
 if(dragging&&down>=0)I(S.board[down],x,y-30,122);
 }
 void Board(){
 B(16,91,668,137,blue,28);I(16,73,152,100);T("Lili",74,208,19);
 int[] needs=game.Needs,match=game.Match();
 for(int i=0;i<needs.Length;i++){float a=139+i*103;B(a,113,92,93,match[i]>=0?mint:0x728aad);B(a+4,117,84,85,0xdceafb);I(needs[i],a+46,159,79);}
 bool ok=match.All(i=>i>=0);
 T("+"+R.payouts[game.Order]+"  /  "+R.experience[game.Order]+" XP",570,119,21,gold);
 Button(ok?L("Átadás","Deliver","Liefern"):match.Count(i=>i>=0)+" / "+needs.Length,480,140,183,63,ok?mint:ink,ok?ink:light);
 B(13,238,674,862,0x375681,23);
 float c=Cell;
 for(int i=0;i<S.board.Length;i++){
 float a=Left+i%R.columns*c,b=246+i/R.columns*c;int v=S.board[i];
 bool pair=selected>=0&&i!=selected&&Game.Pair(v,S.board[selected]);
 if(i==selected||pair)B(a,b,c,c,pair?mint:gold,16);
 B(a+4,b+4,c-8,c-8,i>=S.open?blue:pair?0xafffea:(i%R.columns+i/R.columns)%2==0?0xc1dbef:0xd9ecfa,14);
 if(i>=S.open){T("+"+(i-S.open+1),a+c/2,b+c/2,22,light);continue;}
 if(v==0||dragging&&down==i)continue;
 float z=c*.86f;if(i==flash&&clock<until)z+=18*(float)Math.Sin((until-clock)*8);
 I(v,a+c/2,b+c/2,z);
 if(v>=13){int g=v-13;B(a+7,b+c-31,c-14,26,ink,10);T(S.stock[g]>0?"× "+S.stock[g]:Math.Max(0,S.ready[g]-Now)+" s",a+c/2,b+c-18,18,mint);}
 else{B(a+5,b+c-29,25,24,ink,10);T(""+((v-1)%4+1),a+17,b+c-17,16,white);}
 }
 if(game.undo>=0){T("+"+game.price,160,1134,24,gold);Button(L("Visszavonás","Undo","Rückgängig"),420,1106,255,54,gold);}
 else if(selected>=0&&S.board[selected]>0){int v=S.board[selected];T(Name(v),174,1134,24);
 if(v<=12){Button(L("Elrak","Store","Lagern"),350,1106,157,54,mint);Button(L("Elad","Sell","Verkauf"),516,1106,159,54,gold);}
 else T(L("Érintés = "+R.cost+" energia","Tap = "+R.cost+" energy","Tippen = "+R.cost+" Energie"),498,1134,22,mint);}
 else T(game.Empty()<0?Full():L("Húzd egymásra az azonos tárgyakat!","Drag matching items together!","Ziehe gleiche Teile aufeinander!"),350,1134,23,light);
 }
 void Panel(){
 T(page==1?L("Raktár","Storage","Lager"):page==2?L("Gyűjtemény","Collection","Sammlung"):L("Beállítások","Settings","Optionen"),350,165,42,mint);
 T(S.xp+" XP    /    "+S.done+" "+L("rendelés","orders","Aufträge"),350,236,26,light);
 if(page==3){Button(new[]{"Magyar","English","Deutsch"}[S.language],90,350,520,85,mint);
 Button(L("Rezgés","Vibration","Vibration")+"   "+(S.vibration?L("Be","On","An"):L("Ki","Off","Aus")),90,475,520,85,gold);I(15,350,780,260);T("IT MERGE    •    0.1.0",350,963,24,light);return;}
 for(int i=0;i<(page==1?S.bag.Length:12);i++){
 float a=30+i%4*160,b=310+i/4*160;B(a+5,b+5,150,150,blue);
 int v=page==1?S.bag[i]:(S.seen&(1<<i))!=0?i+1:0;
 if(v>0)I(v,a+80,b+80,126);else if(page==2)T("?",a+80,b+80,48,light);}
 T(page==1?L("Érintsd meg a tárgyat a kivételhez.","Tap an item to retrieve it.","Antippen, um ein Teil zu holen."):L("Érintsd meg a felfedezett eszközöket.","Tap a discovered item.","Entdecktes Gerät antippen."),350,855,23,light);
 }
}
}

