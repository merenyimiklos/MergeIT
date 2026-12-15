using System;
using System.Linq;
namespace TechEmpire {
public static class Catalog {
 public const int Families=20, Levels=10, Stations=8;
 public static readonly int[][] Outputs={
  new[]{0,1,3,14},new[]{2,11,12,13},new[]{5,6,10},new[]{4,8,9},
  new[]{15,16},new[]{19},new[]{17},new[]{7,18}
 };
 public static readonly string[][] Names={
  "Kábel|Router|PC|Switch|Szerver|Processzor|Memória|Videókártya|Merevlemez|SSD|Alaplap|Monitor|Laptop|Telefon|Tűzfal|Szerszám|Alkatrész|Robot|AI-modul|Adatbázis".Split('|'),
  "Cable|Router|PC|Switch|Server|Processor|Memory|Graphics card|Hard disk|SSD|Motherboard|Monitor|Laptop|Phone|Firewall|Tool|Component|Robot|AI module|Database".Split('|'),
  "Kabel|Router|PC|Switch|Server|Prozessor|Speicher|Grafikkarte|Festplatte|SSD|Mainboard|Monitor|Laptop|Telefon|Firewall|Werkzeug|Bauteil|Roboter|KI-Modul|Datenbank".Split('|')
 };
 public static readonly string[][] StationNames={
  "Hálózati doboz|IT-raktár|PC-alkatrészek|Szerverterem|Szerszámosláda|Fejlesztői gép|Robotikai labor|AI-labor".Split('|'),
  "Network kit|IT warehouse|PC parts|Server room|Toolbox|Developer desk|Robotics lab|AI lab".Split('|'),
  "Netzwerkkiste|IT-Lager|PC-Teile|Serverraum|Werkzeugkiste|Entwickler-PC|Robotiklabor|KI-Labor".Split('|')
 };
 static readonly string[] Models={"Pico","Nano","Duo","Nova","Vector","Pulse","Atlas","Nexus","Helios","Aurora"};
 static readonly int[] FamilyIcons={4,8,11,81,82,83,84,85,86,87,88,89,90,91,92,93,94,95,96,105};
 public static int ID(int family,int tier)=>family<3&&tier<=4?1+family*4+tier-1:1000+family*10+tier;
 public static int Family(int id)=>id<=12?(id-1)/4:(id-1001)/10;
 public static int Tier(int id)=>id<=12?(id-1)%4+1:(id-1001)%10+1;
 public static bool Item(int id)=>id>=1&&id<=12||id>=1001&&id<=1200&&ID(Family(id),Tier(id))==id;
 static readonly int[] AdvancedIcons={106,107,108,109,110,111,84,112};
 public static int Icon(int id){
  if(id>=13&&id<=20)return 97+id-13;
  if(id<=12)return id;
  int family=Family(id);
  return family<AdvancedIcons.Length&&Tier(id)>=7?AdvancedIcons[family]:FamilyIcons[family];
 }
 public static int Source(int id){int f=Family(id);return Array.FindIndex(Outputs,row=>Array.IndexOf(row,f)>=0);}
 static readonly string[][] HungarianModels={
  "Patchkábel|Gyors kábel|Kábeldob|Optikai köteg|CAT7 tekercs|CAT8 tekercs|Multimódusú szál|Egymódusú szál|Optikai törzskábel|Optikai gerinc".Split('|'),
  "Mini router|Wi-Fi router|Duó router|Nova router|Wi-Fi 6 router|Wi-Fi 7 router|Irodai router|Rack router|Vállalati router|Gerincrouter".Split('|'),
  "Retro PC|Irodai PC|Gamer PC|Szervertorony|Kompakt PC|Prémium gamer PC|Munkaállomás|Renderállomás|AI-munkaállomás|Szupergép".Split('|'),
  "Mini switch|Asztali switch|16 portos switch|24 portos switch|48 portos switch|Smart switch|PoE switch|Optikai switch|L3 switch|Core switch".Split('|'),
  "Mini szerver|Otthoni szerver|NAS|Toronyszerver|Rack szerver|Blade szerver|Kis klaszter|Virtuális klaszter|Felhőfürt|AI-szerverpark".Split('|'),
  "Egymagos CPU|Kétmagos CPU|Négymagos CPU|Mobil CPU|Hatmagos CPU|Nyolcmagos CPU|Render CPU|Szerver CPU|Chiplet CPU|Auróra CPU".Split('|'),
  "RAM-lapka|Mini DIMM|Asztali DIMM|DDR-modul|Duál RAM|Gyors RAM|ECC RAM|Szerver RAM|HBM-tömb|Memóriabank".Split('|'),
  "Mini VGA|Passzív VGA|Irodai GPU|Játékos GPU|Dupla GPU|Turbó GPU|Renderkártya|AI-gyorsító|Tensor-kártya|GPU-fürt".Split('|'),
  "Mikrolemez|Mobil HDD|Asztali HDD|Archív HDD|Gyors HDD|NAS-lemez|Pro NAS-lemez|Szerverlemez|RAID-polc|Lemeztorony".Split('|'),
  "Flash-modul|Mini SSD|SATA SSD|M.2 SSD|NVMe SSD|Gyors NVMe|Pro NVMe|U.2 SSD|Szerver SSD|Flash-tömb".Split('|'),
  "Tesztlap|Mini alaplap|Irodai lap|ATX alaplap|Játékos lap|Tuninglap|Pro alaplap|Duál CPU-lap|Szerverlap|Klaszterlap".Split('|'),
  "CRT-monitor|Mini LCD|HD-monitor|Full HD kijelző|IPS-monitor|QHD-monitor|4K-monitor|OLED-monitor|8K-monitor|Videófal".Split('|'),
  "Netbook|Alap laptop|Mobil iroda|Ultrabook|Alkotói laptop|Játékos laptop|Pro laptop|Mobil munkaállomás|AI-laptop|Auróra mobilgép".Split('|'),
  "Gombos mobil|Zsebmobil|Okostelefon|LTE-telefon|5G-telefon|Kameramobil|Pro telefon|Hajlítható mobil|AI-telefon|Auróra telefon".Split('|'),
  "Mini tűzfal|Otthoni tűzfal|Szűrődoboz|Irodai tűzfal|VPN-átjáró|Pro tűzfal|Rack tűzfal|Dupla átjáró|Vállalati tűzfal|Tűzfalfürt".Split('|'),
  "Bitfej|Csavarhúzó|Krimpelő|Kábelteszter|Multiméter|Forrasztópáka|Mérőállomás|Optikai mérő|Szervizállomás|Diagnosztikai pad".Split('|'),
  "Alátét|Csavar|Távtartó|Csatlakozó|Adapter|Szerelőkeret|Hűtőborda|Hőcső|Hűtőmodul|Hőcserélő".Split('|'),
  "Szervomotor|Hajtómű|Markoló|Robotkar|Mini robot|Futárrobot|Szerelőrobot|Kutatórobot|Robotcella|Robotraj".Split('|'),
  "Súlymodul|Neuronmag|Perceptron|Tanulómodul|Képosztályozó|Hangmodell|Nyelvi modell|Multimodális AI|Modellfürt|Auróra AI".Split('|'),
  "Adattábla|Helyi tár|Indexelt tár|SQL-tár|Dokumentumtár|Adatpiac|Replikált tár|Adattárház|Elosztott tár|Adattó".Split('|')
 };
 public static string Label(int id,int language)=>language==0?HungarianModels[Family(id)][Tier(id)-1]:Names[language][Family(id)]+" "+Models[Tier(id)-1];
}
public partial class Game {
 // Chapter indices follow the buildings in Headings().
 static readonly int[] stationOrder={0,1,4,2,3,5,6,7};
 public int StationAt(int chapter)=>stationOrder[chapter];
 public bool Unlocked(int g)=>g>=0&&g<Catalog.Stations&&Array.IndexOf(stationOrder,g)<=s.campus;
 public bool Available(int family){
  if(family==3||family==14)return s.campus>=3;
  if(family>=11&&family<=13)return s.campus>=2;
  return Unlocked(Catalog.Source(Catalog.ID(family,1)));
 }
 public void SyncWorkshop(){
  if(s.reserve>0){GiveStamina(s.reserve);s.reserve=0;}
  for(int i=0;i<s.board.Length;i++){
   int id=s.board[i];
   if(id>=13&&id<=20&&!Unlocked(id-13))s.board[i]=0;
  }
  for(int g=0;g<Catalog.Stations;g++){
   if(!Unlocked(g))continue;
   if(!Available(Catalog.Outputs[g][s.output[g]]))s.output[g]=0;
   PlaceStation(g);
  }
  PrepareJobs();
 }
 public void ExpandWorkshop(){
  s.stock=Expand(s.stock,r.charges);Array.Resize(ref s.ready,Catalog.Stations);
  s.stationLevels=Enumerable.Repeat(1,Catalog.Stations).ToArray();
  s.output=new int[Catalog.Stations];s.discovered=new int[Catalog.Families];
  for(int id=1;id<=12;id++)if((s.seen&(1<<(id-1)))!=0)Discover(id);
  foreach(var id in s.board.Concat(s.bag))Discover(id);

  s.musicOn=s.effectsOn=true;s.musicVolume=35;s.effectsVolume=65;
 }
 static int[] Expand(int[] values,int defaultValue){
  var result=Enumerable.Repeat(defaultValue,Catalog.Stations).ToArray();
  Array.Copy(values,result,Math.Min(values.Length,result.Length));return result;
 }
 public bool PlaceStation(int g){
  if(!Unlocked(g)||Array.IndexOf(s.board,g+13)>=0)return false;
  int i=s.open>21?Array.IndexOf(s.board,0,21,s.open-21):-1;
  if(i<0)i=Empty();
  if(i<0)return false;
  undo=-1;s.board[i]=g+13;return true;
 }
 public int Capacity(int g)=>r.charges+2*(s.stationLevels[g]-1);
 public bool ImproveStation(int g){
  if(!Unlocked(g)||s.stationLevels[g]>=MaxStation)return false;
  int cost=UpgradePrice(g);if(s.gold<cost)return false;
  undo=-1;s.gold-=cost;Promote(g);return true;
 }
 public int Make(int g,long now){
  if(!Unlocked(g)||!Available(Catalog.Outputs[g][s.output[g]]))return -1;
  Tick(now);int slot=Empty();
  if(slot<0||s.energy<CraftCost||s.stock[g]<=0)return -1;
  undo=-1;if(s.energy>=r.capacity)s.tick=now;s.energy-=CraftCost;if(s.freeCrafts>0)s.freeCrafts--;s.dayMade++;s.weekMade++;
  int family=Catalog.Outputs[g][s.output[g]];
  int tier=NextTier(g),level=s.stationLevels[g];
  s.quality[slot]=Grade(qualityRoll.Next(10000));
  if(level<MaxStation&&++s.machineXP[g]>=RequiredXP(level))Promote(g);
  if(--s.stock[g]==0)s.ready[g]=now+Recharge(g);
  s.board[slot]=Catalog.ID(family,tier);Discover(s.board[slot]);return slot;
 }
 public bool Found(int id)=>(s.discovered[Catalog.Family(id)]&(1<<(Catalog.Tier(id)-1)))!=0;
}
}
