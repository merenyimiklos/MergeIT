using System;
using System.Linq;
namespace TechEmpire {
public partial class WorkshopUI {
 public Action<string,float> Effect;
 public Action AudioChanged;
 int volumeDrag=-1;
 int station,albumFamily;
 readonly int[] orderSlots=Enumerable.Range(0,8).ToArray();
 readonly bool[] readyBefore=new bool[8];
 public int ClientAt(int slot)=>orderSlots[slot];
 void SortOrders(){
  bool fresh=false;var newlyReady=new bool[8];
  for(int i=0;i<8;i++){
   bool ready=game.Match(i).All(index=>index>=0);
   newlyReady[i]=ready&&!readyBefore[i];fresh|=newlyReady[i];readyBefore[i]=ready;
  }
  var sorted=orderSlots.OrderByDescending(client=>newlyReady[client]?2:readyBefore[client]?1:0).ToArray();
  Array.Copy(sorted,orderSlots,8);
  if(fresh){offset=target=0;}
 }
 void Sound(string name){if(S.effectsOn&&S.effectsVolume>0)Effect?.Invoke(name,S.effectsVolume/100f);}
 void ItemArt(int id,float a,float b,float size){
  I(Catalog.Icon(id),a,b,size);
  if(id>1000){int tier=Catalog.Tier(id);
   B(a+size*.12f,b+size*.10f,size*.34f,size*.34f,tier>=7?0x594392:ink,8);
   T(tier.ToString(),a+size*.29f,b+size*.27f,Math.Max(12,size*.21f),tier>=7?gold:mint);}
 }
 void StationView(){
  if(evolutionHelp){EvolutionHelp();return;}
  for(int k=0;k<=S.campus;k++){
   int i=game.StationAt(k);
   float x=20+(k%2)*333,y=185+(k/2)*83;
   B(x,y,324,74,i==station?mint:blue);
   MachineArt(i,x+41,y+37,69);T(Catalog.StationNames[S.language][i],x+192,y+36,21,i==station?ink:white);
  }
  if(S.campus<7){
   int next=S.campus+1;
   float x=20+(next%2)*333,y=185+(next/2)*83;
   B(x,y,324,74,0x243b59);
   T(L("Következő fejezet","Next chapter","Nächstes Kapitel"),x+162,y+20,17,light);
   T(Headings()[next],x+162,y+49,20,gold);
  }
  if(S.campus<=2){
   T(L("Új gépek a történetben","New machines in Story","Neue Geräte in der Story"),350,426,25,mint);
   T(L("Központ  ›  Történet  ›  Építés","Campus  ›  Story  ›  Build","Campus  ›  Story  ›  Bauen"),350,470,21,light);
  }
  int level=S.stationLevels[station];
  MachinePanel(level);
  var families=Catalog.Outputs[station];
  for(int i=0;i<families.Length;i++){
   if(!game.Available(families[i]))continue;
   float x=26+(i%2)*325,y=619+(i/2)*97;
   B(x,y,315,84,S.output[station]==i?0x176c69:blue);
   ItemArt(Catalog.ID(families[i],1),x+42,y+42,66);
   T(Catalog.Names[S.language][families[i]],x+193,y+42,22);
  }
  string stock=S.stock[station]>0?S.stock[station]+"/"+game.Capacity(station):Math.Max(0,S.ready[station]-Now)+" s";
  Button(L("Gyártás","Produce","Erzeugen")+(S.freeCrafts>0?"   ×"+S.freeCrafts+"   ":"   −"+game.CraftCost+"  ⚡    ")+stock,30,843,640,85,mint);

  if(station>=1&&Array.IndexOf(S.board,13+station)<0)
   Button(L("Táblára helyezés","Place on board","Aufstellen"),30,1048,305,78,blue,white);
  Button(L("Vissza a táblára","Back to board","Zum Spielfeld"),347,1048,322,78,blue,white);
 }
 void StationTap(float a,float b){
  if(evolutionHelp){if(b>=1054&&b<=1129)evolutionHelp=false;return;}
  if(b>=106&&b<=164&&a>=390){evolutionHelp=true;return;}
  if(b>=185&&b<517){int k=(int)((b-185)/83)*2+(a>=350?1:0);if(k<=S.campus)station=game.StationAt(k);else if(k==S.campus+1)page=4;return;}
  if(b>=619&&b<813){
   int k=(int)((b-619)/97)*2+(a>=350?1:0);
   if(k<Catalog.Outputs[station].Length&&game.Available(Catalog.Outputs[station][k])){S.output[station]=k;if(!Guiding)Save();}return;
  }
  if(b>=843&&b<=928){
   int oldLevel=S.stationLevels[station],slot=game.Make(station,Now);
   if(slot>=0)AfterMake(station,slot,oldLevel);
   else Info(game.Empty()<0?Full():S.energy<game.CraftCost?StaminaHelp():L("Újratöltés…","Recharging…","Lädt…"));
  }else if(b>=947&&b<=1020&&S.stationLevels[station]<Game.MaxStation){
   bool plan=a>=364;
   if(plan&&S.blueprints==0){evolutionHelp=true;return;}
   if(plan?game.UsePlan(station):game.ImproveStation(station)){Done();LevelEffect(station);}
   else Info(L("Nincs elég érme.","Not enough coins.","Nicht genug Münzen."));
  }else if(b>=1048&&b<=1126){
   if(a<335&&station>=1&&Array.IndexOf(S.board,13+station)<0){if(game.PlaceStation(station))Done();else Info(Full());}
   else if(a>=347){page=0;selected=-1;}
  }
 }
 void Settings(){
  T(L("Beállítások","Settings","Einstellungen"),350,126,33,mint);
  Button(L("Oktatás újra","Replay guide","Anleitung"),35,162,315,59,mint);
  Button(L("Tippek","Hints","Tipps")+"   "+Switch(S.tutorial!=-1),360,162,305,59,blue,white);
  AudioRow(true,234);AudioRow(false,503);
  Button(L("Rezgés","Vibration","Vibration")+"   "+Switch(S.vibration),36,762,302,78,blue,white);
  Button(L("Nyelv","Language","Sprache")+" • "+new[]{"Magyar","English","Deutsch"}[S.language],351,762,313,78,blue,white);
  if(Notifications!=null)Button(L("Értesítések","Notifications","Mitteilungen"),36,859,628,74,mint);
  if(Privacy!=null)Button(L("Adatvédelem","Privacy","Datenschutz"),36,950,303,70,blue,white);
  if(Cloud!=null)Button(L("Felhőmentés","Cloud saves","Cloud-Speicher"),351,950,313,70,blue,white);
  Button(L("Vissza a játékhoz","Back to game","Zurück zum Spiel"),36,1050,628,83,mint);
 }
 string Switch(bool on)=>on?L("Be","On","Ein"):L("Ki","Off","Aus");
 void AudioRow(bool music,float y){
  int value=music?S.musicVolume:S.effectsVolume;bool enabled=music?S.musicOn:S.effectsOn;
  B(24,y,652,234,blue);
  T(music?L("Háttérzene","Music","Musik"):L("Hangeffektek","Sound effects","Spieleffekte"),224,y+53,29);
  Button(Switch(enabled),478,y+18,166,64,enabled?mint:ink,enabled?ink:white);
  Button("−",52,y+123,75,68,ink,white);Button("+",574,y+123,75,68,ink,white);
  B(153,y+150,393,14,ink,7);
  if(value>0)B(153,y+150,393*value/100,14,enabled?mint:light,7);
  B(141+393*value/100,y+143,26,28,white,13);
  T(value+"%",350,y+198,20,light);
 }
 int settingsReturn;
 void VolumeAt(float x){
 int v=(int)Math.Round(Math.Max(0,Math.Min(1,(x-153)/393))*100);
 if(volumeDrag==0)S.musicVolume=v;else S.effectsVolume=v;
 AudioChanged?.Invoke();
 }
 void SettingsTap(float a,float b){
  if(b>=162&&b<=221&&a>=35&&a<=665){
   if(a<350)StartPractice();
   else {S.tutorial=S.tutorial==-1?-2:-1;Save();}
   return;
  }
  bool music=b<503;float relative=b-(music?234:503);
  if(b>=234&&b<=737){
   if(relative>=18&&relative<=88&&a>=478){
    if(music)S.musicOn=!S.musicOn;else S.effectsOn=!S.effectsOn;
   }else if(relative>=115&&relative<=208){
    int old=music?S.musicVolume:S.effectsVolume;
    int value=Math.Max(0,Math.Min(100,a<140?old-10:a>560?old+10:(int)Math.Round((a-153)*100/393)));
    if(music)S.musicVolume=value;else S.effectsVolume=value;
   }else return;
   AudioChanged?.Invoke();if(!music)Sound("tap");
  }else if(b>=762&&b<=840&&a<345){S.vibration=!S.vibration;if(S.vibration)buzz?.Invoke();}
  else if(b>=762&&b<=840)S.language=(S.language+1)%3;
  else if(b>=859&&b<=933)Notifications?.Invoke();
  else if(b>=950&&b<=1020){if(a>=350)Cloud?.Invoke();else Privacy?.Invoke();}
  else if(b>=1050&&b<=1133)page=settingsReturn;
  Save();
 }
 void Album(){
  T(Catalog.Names[S.language][albumFamily],350,321,32,mint);
  Button("‹",35,281,85,76,blue,white);Button("›",580,281,85,76,blue,white);
  for(int i=0;i<10;i++){
   int id=Catalog.ID(albumFamily,i+1);float x=24+i%5*131,y=420+i/5*172;
   B(x,y,122,155,blue);
   if(game.Found(id))ItemArt(id,x+61,y+63,100);else T("?",x+61,y+64,38,light);
   T((i+1)+"/10",x+61,y+132,19,light);
  }
  var visible=Enumerable.Range(0,Catalog.Families).Where(game.Available).ToArray();
  int total=visible.Select(f=>S.discovered[f]).Sum(mask=>Enumerable.Range(0,10).Count(bit=>(mask&(1<<bit))!=0));
  T(total+" / "+visible.Length*10,350,850,30,gold);
  T(L("Elérhető gyűjtemények","Available collections","Verfügbare Sammlungen")+"   "+visible.Length+" / 20",350,912,23,light);
  Button(L("Ritka tárgyak","Rare items","Seltene Stücke")+"   "+game.Relics+"/8",36,1085,628,69,blue,white);
  if(S.campus<7)Button(L("Történet","Story","Story")+"   ›   "+Headings()[S.campus+1],36,990,628,82,mint);
 }
}
}
