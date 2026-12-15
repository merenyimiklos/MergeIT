using System;
using System.Linq;
namespace TechEmpire {
public interface SoftFocus {void Fog(float x,float y,float width,float height);}
public partial class WorkshopUI {
 sealed class Step {
  public readonly int screen,left,top,w,h;
  public readonly string action;
  public readonly string[] text;
  public Step(int page,int x,int y,int width,int height,string kind,params string[] lines){
   screen=page;left=x;top=y;w=width;h=height;action=kind;text=lines;
  }
  public bool Inside(float a,float b)=>a>=left&&a<left+w&&b>=top&&b<top+h;
  public int Card=>top+h<=837?856:85;
  public bool Explanation=>action=="read"||action=="recipe"||action=="plot"||action=="end"||action=="offer"||action=="hint";
 }
 static readonly Step[] tour={
   new Step(0,20,242,660,195,"read","Üdv a garázsban! Én vagyok Lili. Építsünk együtt egy kis műhelyből IT-központot!","Welcome! I'm Lili. Let's turn this little garage into an IT campus!","Willkommen! Ich bin Lili. Bauen wir aus dieser Garage ein IT-Zentrum!"),
   new Step(0,274,14,405,64,"read","A gyártáshoz állóképesség kell. A jutalmakkal 100 fölé mehetsz. 100 alatt újra töltődik.","Energy refills over time. Use it to make parts. Spend coins on buildings and machines.","Energie lädt sich auf. Du brauchst sie für Teile. Mit Münzen baust du Gebäude und Geräte aus."),
   new Step(0,16,91,666,138,"swipe","Nyolc vevő vár rád. Húzd balra a kártyákat, hogy a többieket is lásd!","Eight customers are waiting. Swipe the cards to the left to see more!","Acht Kunden warten. Wische die Karten nach links, um mehr zu sehen!"),
   new Step(0,21,99,78,109,"tap","Mei portréja megnyitja a teljes listáját. Koppints rá, hogy megnézzük a kérését!","Tap Mei's portrait to inspect her whole order.","Tippe auf Meis Bild, um ihren ganzen Auftrag zu sehen."),
   new Step(0,54,431,590,74,"list","A türkiz keret azt jelenti, hogy megvan a tárgy. Koppints a második sorra a receptért!","A mint border means you have the item. Tap the second row to see its recipe.","Ein grüner Rahmen zeigt vorhandene Teile. Tippe auf die zweite Zeile für das Rezept."),
   new Step(0,50,348,600,222,"recipe","Két egyforma kábelből lesz egy jobb kábel. Felül látod, melyik gép készíti az alapdarabot.","Two matching cables make a better one. The machine above makes the base item.","Zwei gleiche Kabel ergeben ein besseres. Oben siehst du die Quelle des ersten Teils."),
   new Step(0,595,262,56,52,"close","A tárgyikon rögtön a recepthez vezet. Most zárd be a súgót az X-szel!","An item icon opens its recipe directly. Tap X to close the help panel.","Ein Symbol öffnet das Rezept direkt. Schließe die Hilfe mit X."),
   new Step(0,397,246,188,94,"merge","Húzd az egyik szürke routert a másikra! A sárga kábeleket hagyd külön a rendelésemhez.","Drag one grey router onto the other. Keep the yellow cables separate for my order.","Ziehe einen grauen Router auf den anderen. Lass die gelben Kabel für mich getrennt."),
   new Step(0,109,173,220,40,"deliver","Kész a rendelésem, ezért előreugrott! Koppints az Átadás gombra az érmékért és a tapasztalatért.","My order is ready and moved to the front! Tap Deliver to earn coins and XP.","Mein Auftrag steht jetzt vorn! Tippe auf Liefern für Münzen und Erfahrung."),
   new Step(0,21,997,658,95,"read","Az első átadással megnyílt egy mező. Minden újabb rendelés helyet szabadít fel az utolsó sorban.","Your first delivery unlocked a tile. Keep delivering to open the bottom row.","Die erste Lieferung öffnet ein Feld. Weitere Lieferungen schalten die letzte Reihe frei."),
   new Step(0,25,250,85,85,"make","Koppints a hálózati dobozra! Egy energiáért kábelt készít. A szám a maradék töltet.","Tap the network kit to make a cable for one energy. The number shows charges left.","Tippe auf die Netzwerkkiste. Ein Kabel kostet eine Energie. Die Zahl zeigt den Vorrat."),
   new Step(0,118,250,85,85,"select","Az új kábel az első üres helyre került. Jelöld ki egy koppintással!","Your new cable went to the first free tile. Tap it to select it.","Das Kabel liegt auf dem ersten freien Feld. Tippe darauf."),
   new Step(0,423,1106,123,53,"store","Az Elrak gombbal helyet nyersz. Az Elad érmét adna a tárgyért. Most tedd el a kábelt!","Store frees space. Sell would exchange the part for coins. Store the cable now.","Lagern schafft Platz. Verkauf bringt Münzen. Lagere jetzt das Kabel ein."),
   new Step(0,286,1175,121,53,"tap","A raktárban biztonságban vannak a félretett tárgyak. Nyisd meg a Raktár fület!","Open Storage to find your saved parts.","Öffne das Lager für deine abgelegten Teile."),
   new Step(1,36,316,147,147,"tap","Koppints a kábelre, hogy visszakerüljön a táblára. Csak onnan adhatod át a vevőnek.","Tap the cable to return it. Customers only take items from the board.","Tippe auf das Kabel. Nur Teile auf dem Spielfeld kannst du liefern."),
   new Step(0,17,1107,138,50,"tap","A gépeknél választhatod ki, mit gyártsanak. Nyisd meg a Gépek menüt!","Choose what each machine produces. Open Machines.","Unter Geräte wählst du die Produkte. Öffne das Menü."),
   new Step(11,353,621,309,80,"tap","A doboz routert is tud készíteni. Válaszd ki a routert! A táblán is ezt fogja adni.","Select Router. The kit will also make routers when tapped on the board.","Wähle Router. Die Kiste gibt dann auch auf dem Spielfeld Router aus."),
   new Step(11,33,845,634,80,"produce","Koppints a Gyártás gombra! Ha elfogynak a töltetek, a gép rövid pihenő után újra működik.","Tap Produce. When charges run out, the machine takes a short break to refill.","Tippe auf Erzeugen. Ist der Vorrat leer, lädt das Gerät nach einer kurzen Pause auf."),
   new Step(11,31,946,638,77,"read","Gyártással gép-XP-t kapsz. Érmével vagy tervrajzzal azonnal szintet léphetsz.","Craft for machine XP. Level up instantly with coins or a blueprint.","Produktion gibt Geräte-XP. Münzen oder Baupläne bringen sofort eine Stufe."),
   new Step(11,418,1175,121,53,"tap","Nyisd meg az Albumot! Itt gyűlnek az eddig felfedezett tárgyaid.","Open Album to see what you've discovered.","Öffne das Album für deine Entdeckungen."),
   new Step(2,581,283,82,71,"tap","Minden családnak tíz szintje van. A kérdőjel még ismeretlen tárgyat jelöl. Lapozz jobbra!","Each family has ten tiers. A question mark hides an undiscovered item. Tap the right arrow.","Jede Sammlung hat zehn Stufen. Fragezeichen verbergen neue Teile. Tippe rechts."),
   new Step(2,550,1175,121,53,"tap","Az új gyűjteményeket a történet nyitja meg. Előbb nézzük meg a Jutalom fület!","Story chapters unlock more collections. Open Rewards first.","Die Story öffnet mehr Sammlungen. Öffne zuerst die Prämien."),
   new Step(5,28,281,644,106,"read","Naponta jár ajándék. A lenti küldetésekért ládákat nyithatsz, bennük extra állóképességgel.","Claim a gift each day. Day seven adds gems. You can collect today's gift later.","Hole täglich ein Geschenk. Tag sieben bringt Diamanten. Du kannst es heute noch abholen."),
   new Step(5,153,1175,122,53,"tap","Irány a Központ! Megvan az első rendelésünk, most már építkezhetünk.","Open Campus! Our first delivery lets us start building.","Öffne den Campus! Nach der ersten Lieferung können wir bauen."),
   new Step(8,532,190,66,52,"tap","Két ujjal nagyíthatsz, egy ujjal mozgathatod a várost. Most koppints a pluszra!","Pinch to zoom and drag to explore. Tap the plus button now!","Ziehe die Stadt mit einem Finger und zoome mit zwei. Tippe jetzt auf Plus."),
   new Step(8,42,1074,365,58,"tap","A városban külön telkek is vannak. Keressünk egyet a kiemelt gombbal!","Find a lot for an extra building using the highlighted button.","Suche mit der markierten Taste ein Grundstück für ein weiteres Gebäude."),
   new Step(8,27,975,646,164,"plot","A nyilakkal választhatsz épületet. A bónusz a műhelyben is segít. Most még nem költünk rá.","The arrows change building type. Bonuses help your workshop. Let's save our coins for now.","Die Pfeile ändern den Gebäudetyp. Boni helfen der Werkstatt. Wir sparen erst einmal."),
   new Step(8,246,98,208,57,"tap","A telkek mellett a főépületet is fejlesztheted. Nyisd meg a Történetet!","The main building has its own upgrades. Tap Story.","Auch das Hauptgebäude wächst. Tippe auf Story."),
   new Step(4,24,686,651,136,"read","Minden fejezetben más segít a városnak. A következő épület új gépet és gyűjteményt nyit meg.","Meet a new helper in each chapter. Each new building unlocks a machine and collections.","Jedes Kapitel bringt Hilfe, ein neues Gerät und neue Sammlungen."),
   new Step(4,62,914,575,76,"build","Építsük meg a szervizt! Koppints az Építésre. Ez 120 érmébe kerül, és megnyitja az IT-raktárt.","Tap Build to open the repair shop. It costs 120 coins and unlocks the IT warehouse.","Tippe auf Bauen. Für 120 Münzen öffnest du den PC-Service und das IT-Lager."),
   new Step(4,157,265,386,385,"read","Elkészült a szerviz! Mostantól PC-t is gyárthatsz. A vevők csak elérhető tárgyakat kérnek.","Your shop is open! You can make PCs now. Customers only request available parts.","Der Service ist offen! Du kannst PCs bauen. Kunden fragen nur nach verfügbaren Teilen."),
   new Step(4,470,98,208,57,"tap","Az építkezés három heti pontot is adott. Nyisd meg az Eseményeket!","Building earned three weekly points. Open Events!","Der Bau bringt drei Wochenpunkte. Öffne Events!"),
   new Step(7,25,549,650,355,"read","Átadással, építéssel és minijátékokkal gyűjthetsz pontot. A heti ládákhoz 5, 12 és 20 pont kell.","Deliver, build and play to unlock weekly chests at 5, 12 and 20 points.","Liefere, baue und spiele. Wochenkisten öffnen bei 5, 12 und 20 Punkten."),
   new Step(7,67,934,566,74,"tap","Nézzük meg a négy külön pályát! Egyik sem fogyaszt műhelyenergiát.","Open the four event maps. None uses workshop energy.","Öffne die vier Eventkarten. Sie kosten keine Werkstattenergie."),
   new Step(9,23,263,654,194,"read","A LAN Party összevonós kihívás. A Retro PC-nél párokat keresel, az AI Expón a sorrendet figyeled.","Merge in LAN Party, find pairs in Retro PC and repeat the sequence in AI Expo.","Verbinde bei LAN Party, finde Paare in Retro PC und merke dir die Folge bei AI Expo."),
   new Step(9,23,893,654,194,"read","A Fiber Festen kábeleket forgatsz. Minden pálya négy fordulós. Első belépéskor külön is segítek.","Rotate cables in Fiber Fest. Each game has four rounds. I'll help when you open one.","Drehe Kabel im Fiber Fest. Jedes Spiel hat vier Runden. Beim ersten Start helfe ich dir."),
   new Step(9,12,14,244,61,"tap","A bal felső gomb mindig kéznél van. Nyisd meg a Beállításokat!","The top left button is always available. Open Settings.","Oben links kommst du immer zu den Einstellungen. Öffne sie jetzt."),
   new Step(3,25,234,650,503,"read","A zene és az effektek külön némíthatók. A csúszkával vagy a két gombbal állíts hangerőt.","Music and effects have separate switches. Use the sliders or buttons to change volume.","Musik und Effekte sind getrennt. Regler und Tasten ändern die Lautstärke."),
   new Step(3,34,162,632,60,"read","Itt bármikor újrakezdheted az oktatást gyakorlótáblán. A későbbi tippeket külön kikapcsolhatod.","Replay the guide on a practice board anytime. You can also turn off future tips.","Hier kannst du auf einem Übungsfeld neu starten und spätere Tipps abschalten."),
   new Step(3,22,1175,121,53,"tap","Vissza a Műhelybe! Próbáljuk ki a szerviz új gépét.","Back to Workshop! Let's try your new machine.","Zurück zur Werkstatt! Teste das neue Gerät."),
   new Step(0,24,531,87,87,"pc","Koppints az új IT-raktárra! Elkészül az első számítógéped, és bekerül az Albumba.","Tap the IT warehouse to make your first PC and add it to the Album.","Tippe auf das IT-Lager. Dein erster PC kommt ins Album."),
   new Step(0,116,247,278,186,"end","Az első PC kész! Három teljesített rendelésnél jöhet a szaküzlet. Most már te vezeted a műhelyt!","First PC built! After three deliveries you can open a store. The workshop is yours!","Der erste PC ist fertig! Nach drei Lieferungen kannst du den Laden öffnen. Du bist dran!"),
 };
 static readonly Step offer=new Step(0,20,245,660,185,"offer",
  "Megnéznéd az oktatást? Külön gyakorlótáblán játszunk. A saját mentésed változatlan marad.",
  "Try the guide on a practice board? Your own workshop and resources will stay unchanged.",
  "Anleitung auf einem Übungsfeld starten? Dein Spielstand bleibt unverändert.");
 Game practice;
 Step guide;
 bool guideTouch;
 float gx,gy,fx,fy,missUntil;
 public bool Guiding=>guide!=null;
 public bool Practicing=>practice!=null;
 public int GuideLength=>tour.Length;
 public string GuideAction=>guide?.action;
 // Positive indices are live checkpoints. -1 suppresses future tips, -2 allows them.
 void InitGuide(bool loaded){
  if(S.tutorial==0){
   if(loaded){guide=offer;return;}
   S.tutorial=1;
  }
  if(S.tutorial>tour.Length)S.tutorial=-2;
  if(S.tutorial>0)ShowStep();
 }
 void ShowStep(){
  guide=tour[S.tutorial-1];page=guide.screen;
  helpItem=-1;offset=target=0;toastEnd=missUntil=0;
  if(guide.action=="list"||guide.action=="recipe"||guide.action=="close"){
   customer=4;helpItem=guide.action=="list"?0:2;
  }
  if(guide.action=="store")selected=1;
  if(guide.action=="plot"){lot=0;kind=0;cx=(U[0]-V[0])*DX;cy=(U[0]+V[0])*DY;}
  if(page==11)station=0;
  if(page==3)settingsReturn=0;
 }
 void ResetView(){
  evolutionHelp=toolsOpen=picking=false;toolSlot=-1;burstText=null;
  rewardTab=0;lastLevel=game.Level;Cancel();helpItem=selected=lot=-1;offset=target=cx=cy=0;zoom=.92f;station=albumFamily=page=0;
  choice=won=lit=wrongA=wrongB=-1;toastEnd=missUntil=until=builtUntil=construction=0;
  for(int i=0;i<8;i++){orderSlots[i]=i;readyBefore[i]=false;}
  SortOrders();
 }
 void StartPractice(){
  if(practice!=null)return;
  if(S.tutorial==0){S.tutorial=-2;Save();}
  practice=game;game=new Game(practice.r,Now);
  S.language=practice.s.language;S.vibration=practice.s.vibration;
  S.musicOn=practice.s.musicOn;S.musicVolume=practice.s.musicVolume;
  S.effectsOn=practice.s.effectsOn;S.effectsVolume=practice.s.effectsVolume;
  S.tutorial=1;game.Tick(Now);ResetView();ShowStep();
 }
 void ExitGuide(bool skipped){
  bool hint=guide.action=="hint";
  guide=null;guideTouch=false;
  if(practice!=null){game=practice;practice=null;game.Tick(Now);}
  if(!hint)ResetView();
  if(hint&&page==10&&mode==2)showStart=clock+.45f;
  S.tutorial=skipped?-1:-2;Save();
 }
 void Advance(){
  if(guide==offer){StartPractice();return;}
  if(guide.action=="hint"||S.tutorial>=tour.Length){ExitGuide(false);return;}
  S.tutorial++;ShowStep();Save();
 }
 public void Down(float a,float b){
  if(AlertsOpen){pressedAlert=AlertHit(a,b);return;}
  if(celebrating||spinning)return;
  if(!Guiding){GameDown(a,b);return;}
  guideTouch=true;gx=fx=a;gy=fy=b;
 }
 public void Drag(float a,float b){
  if(AlertsOpen)return;
  if(celebrating||spinning)return;
  if(!Guiding){GameDrag(a,b);return;}
  if(guideTouch){
   fx=a;fy=b;
   if(guide.action=="swipe"&&guide.Inside(gx,gy))offset=target=Math.Max(0,gx-a);
  }
 }
 public void Up(float a,float b){
  if(AlertsOpen){AlertUp(a,b);return;}
  if(spinning)return;
  if(celebrating){if(clock-openAt>.75f)celebrating=false;return;}
  if(!Guiding){
   int prevPage=page,chapter=S.campus,done=S.done,prevStation=station,level=S.stationLevels[station];
   GameUp(a,b);
   if(!Guiding&&!celebrating&&S.tutorial==-2)CheckHint(prevPage,chapter,done,prevStation,level);
   return;
  }
  if(!guideTouch)return;
  guideTouch=false;
  if(guide.action=="swipe")offset=target=0;
  int row=guide.Card+257;
  bool tap=Math.Abs(a-gx)+Math.Abs(b-gy)<30;
  if(tap&&b>=row&&b<=row+66&&gy>=row&&gy<=row+66){
   if(a>=60&&a<=310&&gx>=60&&gx<=310){ExitGuide(true);return;}
   if(guide.Explanation&&a>=330&&a<=640&&gx>=330&&gx<=640){Sound("tap");Advance();return;}
  }
  bool ok=guide.Inside(gx,gy)&&guide.Inside(a,b);
  if(guide.action=="merge")ok&=Hit(gx,gy)+Hit(a,b)==9&&Hit(gx,gy)!=Hit(a,b);
  else if(guide.action=="swipe")ok&=gx-a>=80;
  else ok&=tap&&!guide.Explanation;
  if(!ok){missUntil=clock+1.25f;return;}
  int merges=S.merges,orders=S.done,energy=S.energy,chapterBefore=S.campus;
  GameDown(gx,gy);GameUp(a,b);
  switch(guide.action){
   case "merge":ok=S.merges>merges;break;
   case "deliver":ok=S.done>orders;break;
   case "build":ok=S.campus>chapterBefore;break;
   case "make":case "produce":case "pc":ok=S.energy<energy;break;
   case "store":ok=S.bag[0]==1;break;
   case "list":ok=helpItem==2;break;
   case "tap":ok=page==tour[S.tutorial].screen;break;
  }
  if(ok)Advance();else{missUntil=clock+1.25f;Save();}
 }
 void Hint(int bit,int a,int b,int w,int h,string hu,string en,string de){
  if((S.guideSeen&(1<<bit))!=0)return;
  S.guideSeen|=1<<bit;guide=new Step(page,a,b,w,h,"hint",hu,en,de);toastEnd=missUntil=0;Save();
 }
 void CheckHint(int previous,int chapter,int done,int oldStation,int level){
  if(toolsOpen){
   Hint(25,27,838,646,263,"Jelölj ki egy eszközt! A táblán csak a világos tárgyak választhatók. Bezáráskor semmi sem fogy.",
    "Select a tool. Only highlighted parts are valid targets. Closing costs nothing.",
    "Werkzeug wählen. Nur helle Teile sind gültige Ziele. Schließen kostet nichts.");
  }else if(S.campus>chapter){
   int g=game.StationAt(S.campus);var label=Catalog.StationNames[S.language][g];
   Hint(S.campus,151,257,398,381,label+" megnyílt! A Gépek menüben válassz terméket. Az Albumba az első gyártáskor kerül be.",
    label+" unlocked! Choose a product in Machines. Make one to add it to your Album.",
    label+" freigeschaltet! Wähle ein Produkt und stelle es für dein Album her.");
  }else if(page==10&&previous==9&&Run.round<4){
   string[] hu={"Húzd egymásra az azonos eszközöket. A felső célikon mutatja, mit kell létrehoznod.",
    "Fordíts fel két kártyát. Jegyezd meg, hol voltak az eltérő jelek, és keresd meg az összes párt!",
    "Figyeld a villanásokat, majd koppints ugyanabban a sorrendben. A mintát újra lejátszhatod.",
    "Egy koppintás negyed fordulat. Forgasd a kábeleket úgy, hogy minden mező csatlakozzon!"};
   string[] en={"Drag matching devices together to make the target at the top.","Flip two cards and remember their positions. Find all pairs.","Watch the flashes, then repeat the sequence. Replay it if needed.","Tap to rotate cables a quarter turn. Connect every tile."};
   string[] de={"Verbinde gleiche Geräte, bis das Ziel oben erreicht ist.","Decke zwei Karten auf. Merke dir die Positionen und finde alle Paare.","Merke dir die Lichter und tippe sie in der gleichen Reihenfolge an.","Drehe die Kabel durch Tippen, bis alle Felder verbunden sind."};
   if(mode==2&&(S.guideSeen&(1<<(8+mode)))==0)showStart=float.PositiveInfinity;
   Hint(8+mode,40,440,620,502,hu[mode],en[mode],de[mode]);
  }else if(S.done>done&&S.done%5==0&&S.done<=40){
   int tier=2+S.done/5;
   Hint(11+S.done/5,16,92,668,126,"Új rendelési szint: "+tier+". A tárgyikonon megnézheted, mennyi alapdarab kell hozzá.",
    "Orders can now reach tier "+tier+". Tap an item for its recipe.","Aufträge bis Stufe "+tier+" sind möglich. Tippe auf ein Teil für sein Rezept.");
  }else if(page==11&&previous==11&&station==oldStation&&S.stationLevels[station]>level){
   Hint(20,25,836,650,94,"Több töltet, rövidebb pihenő! A gépnél látod a következő tárgy szintjét.",
    "More charges and faster refills! Check the next tier on the machine.",
    "Mehr Vorrat und kürzere Pausen! Das Gerät zeigt die nächste Stufe an.");
  }else if(page==0&&game.Empty()<0){
   Hint(23,282,1174,128,56,"Megtelt a tábla. Vond össze a párokat, vagy jelölj ki egy tárgyat, és tedd a raktárba!",
    "Board full. Merge pairs or select an item and store it.","Feld voll. Verbinde Paare oder lagere Teile ein.");
  }else if(page==10&&won>=0){
   Hint(24,56,572,588,304,"A forduló jutalma már a tiéd. A heti váltáskor új pályák várnak.",
    "Round rewards are already yours. New puzzles arrive each week.","Die Belohnung gehört dir. Jede Woche gibt es neue Aufgaben.");
  }else if(page==0&&game.undo>=0){
   Hint(21,420,1106,254,55,"Véletlenül adtad el? A következő tárgyművelet előtt még visszavonhatod.",
    "Sold by mistake? Undo before your next item action.","Versehentlich verkauft? Vor der nächsten Aktion kannst du es rückgängig machen.");
  }else if(page==8&&construction>clock&&lastLot>=0){
   Hint(22,28,968,644,175,"Az épület bónusza már aktív. Ugyanezen a telken a negyedik szintig fejlesztheted.",
    "The bonus is active. Upgrade this plot up to level four.","Der Bonus ist aktiv. Baue hier bis Stufe vier aus.");
  }
 }
 void DrawGuide(){
  var t=guide;
  int a=t.left,b=t.top,w=t.w,h=t.h,c=t.Card;
  if(p is SoftFocus soft)soft.Fog(a,b,w,h);
  const int dim=unchecked((int)0xbb04122b);
  B(0,0,700,b,dim,0);B(0,b+h,700,1240-b-h,dim,0);
  B(0,b,a,h,dim,0);B(a+w,b,700-a-w,h,dim,0);
  float pulse=2+(float)Math.Sin(clock*4)*1.6f;
  int edge=clock<missUntil?gold:mint;
  float thick=3+pulse;
  B(a-3,b-thick,w+6,thick,edge,2);B(a-3,b+h,w+6,thick,edge,2);
  B(a-thick,b,thick,h,edge,2);B(a+w,b,thick,h,edge,2);
  bool drag=t.action=="merge"||t.action=="swipe";
  if(drag){
   float k=(clock*0.72f)%1;
   float u=t.action=="merge"?444+94*k:548-355*k,v=b+h/2;
   B(u-17,v-17,34,34,ink,17);B(u-12,v-12,24,24,white,12);
   if(guideTouch&&t.Inside(gx,gy)&&t.action=="merge")ItemArt(5,fx,fy-24,92);
  }
  float pointer=Math.Max(54,Math.Min(646,a+w/2));
  float tip=c>b?b+h+22+pulse:b-22-pulse;
  float tail=tip+(c>b?13:-13);
  p.Line(pointer-12,tail,pointer,tip,6,gold);p.Line(pointer+12,tail,pointer,tip,6,gold);
  B(29,c+6,642,342,0x040f24,30);B(28,c,644,342,0x31577b,30);B(31,c+3,638,336,ink,27);
  bool live=t!=offer&&t.action!="hint";
  string label=live?(Practicing?L("Gyakorlás","Practice","Übung"):L("Oktatás","Tutorial","Anleitung")):L("Lili tippje","Lili's tip","Lilis Tipp");
  I(17,99,c+59,92);T(label,238,c+47,26,mint);
  T(live?S.tutorial+" / "+tour.Length:"MergeIT",562,c+47,23,light);
  B(157,c+79,465,9,blue,4);B(157,c+79,live?465f*S.tutorial/tour.Length:465,9,mint,4);
  string message=t.text[S.language];
  string line="";int n=0;
  foreach(string word in message.Split(' ')){
   if(line.Length+word.Length>39){T(line,350,c+126+n*33,23);n++;line="";}
   line+=line.Length==0?word:" "+word;
  }
  T(line,350,c+126+n*33,23);
  if(clock<missUntil)T(t.Explanation?L("A lenti gombbal lépj tovább!","Use the button below.","Nutze die Taste unten."):L("Próbáld a kiemelt részen!","Try the highlighted area.","Versuche es im Rahmen."),350,c+232,19,gold);
  Button(t.action=="hint"?L("Tippek ki","Hints off","Tipps aus"):L("Átugrás","Skip","Überspringen"),60,c+257,250,65,blue,white);
  if(t.Explanation){
   string next=t==offer?L("Gyakorlás","Practice","Üben"):t.action=="end"||t.action=="hint"?L("Rendben","Got it","Verstanden"):L("Tovább  ›","Next  ›","Weiter  ›");
   Button(next,330,c+257,310,65,mint);
  }else T(drag?L("Húzd a jelzés szerint","Follow the motion","Folge der Bewegung"):L("Koppints a keretben","Tap inside the frame","Tippe im Rahmen"),482,c+289,22,gold);
 }
}
}
