using System;
using System.Linq;
namespace TechEmpire {
public partial class WorkshopUI {
 float offset,origin,target,builtUntil;
 bool scrolling;
 int customer;
 readonly string[] people={"Lili","Márton","Nóra","Beni","Mei","Áron","Ilona","Dani"};
 string[] Headings()=>L("Garázsműhely|Számítógép-szerviz|Műhely és szaküzlet|Hálózati iroda|Szervercsarnok|Adatközpont|Robotikai labor|Auróra IT-központ",
 "Garage|Repair shop|Computer store|Network office|Server hall|Data center|Robotics lab|Aurora IT Campus",
 "Garage|PC-Service|Computerladen|Netzwerkbüro|Serverhalle|Rechenzentrum|Robotiklabor|Aurora IT-Zentrum").Split('|');
 string Story(int i)=>L(
 "Kinyitottam a garázst. Ha lesz internet,|holnap már javításokat is vállalhatunk!~A diákjaim gépeket hoztak felújításra.|Nyissunk boltot a szerviz mellett!~A rendelőt is kössük be a hálózatba.|Kell egy iroda, ahonnan mindenkit elérünk.~A városi bajnokságra százan neveztek!|Saját szerverekkel elbírjuk a forgalmat.~Már három pékségből jönnek a rendelések.|Építsünk közös adatközpontot!~Megvannak a robotlabor tervei.|Itt készülhet el az első futárrobotunk.~A könyvtár a laborhoz csatlakozna.|Fogjuk össze a város összes műhelyét!~Megnyílt az Auróra IT-központ!|Nyolcan építettük fel egyetlen garázsból.",
 "The garage is open. Get us online|and we can start repairing computers!~My students brought PCs for repair.|Let's open a shop next door!~Connect my clinic too. We need|a dedicated network office.~A hundred players signed up!|Let's host the tournament ourselves.~Three bakeries now share one shop.|We need a data center!~The plans are ready. Let's build|our first courier robot in a new lab.~The library wants to join the lab.|Bring all our workshops together!~Aurora Campus is open! Eight neighbors|built it all from one garage.",
 "Die Garage ist offen. Mit Internet|können wir morgen PCs reparieren!~Meine Klasse bringt alte PCs.|Eröffnen wir nebenan einen Laden!~Auch die Praxis braucht Internet.|Bauen wir ein Netzwerkbüro!~Hundert Spieler sind angemeldet!|Wir brauchen eigene Server.~Drei Bäckereien teilen sich einen Shop.|Wir brauchen ein Rechenzentrum!~Die Pläne sind fertig. Bauen wir|im Labor unseren ersten Lieferroboter!~Die Bibliothek möchte mitmachen.|Verbinden wir alle Werkstätten!~Das Aurora-Zentrum ist eröffnet!|Zu acht haben wir es geschafft.").Split('~')[i];
 void Orders(){
 for(int slot=0;slot<8;slot++){
 int i=ClientAt(slot);float a=16+334*slot-offset;if(a>698||a+326<0)continue;
 int n=game.Job(i);var needs=game.Items(i);var ids=game.Match(i);bool ready=ids.All(v=>v>=0);
 B(a,91,326,128,ready?0x156c69:blue,22);
 I(17+i,a+46,146,83);T(people[i],a+46,199,18);
 for(int j=0;j<needs.Length;j++){
 float left=a+96+74*j;
 B(left,101,68,67,ids[j]>=0?mint:0x829dc0,13);B(left+4,105,60,59,0xe7f4ff,11);ItemArt(needs[j],left+34,134,54);}
 if(ready)B(a+91,172,226,41,mint,13);
 T(ready?L("Átadás","Deliver","Liefern")+"  +"+game.OrderValue(n,ids)+" ●":"+"+game.Coins(n)+" ●   /   "+game.Experience(n)+" XP",a+204,193,20,ready?ink:gold);
 }
 B(14,225,672,6,blue,3);B(14+offset/334*84,225,168,6,mint,3);
 }
 static readonly int[] bonusRows={0,1,5,6},eventRows={2,3,4};
 string Festival=>new[]{"LAN Party","Retro PC","AI Expo","Fiber Fest"}[S.week%4];
 string Pitch=>L("Beni a városi döntőre készül!|Márton régi gépeket ment az iskolának.|Áron robotbemutatót szervez!|Nóra összekötné a rendelőket.",
 "Beni is hosting the city finals!|Márton restores old school PCs.|Áron is planning a robot show!|Nóra is connecting the clinics.",
 "Beni plant das Stadtfinale!|Márton rettet alte Schul-PCs.|Áron plant eine Robotershow!|Nóra vernetzt die Praxen.").Split('|')[S.week%4];
 int Host=>new[]{20,18,22,19}[S.week%4];
 void CampaignTap(float a,float b){
 if(page==5&&(rewardTab!=0||b<=175)){RewardAction(a,b);return;}
 if(page==5&&b>=1027&&b<=1105&&a>=62&&a<=638){
  int tier=game.Chest;
  string loot="+"+game.ChestEnergy+" ⚡    +"+15*(tier+1)+" ●"+(tier==2?"    +2 ◆":"");
  int award=S.toolDrop;
  if(game.ClaimCrate(Now)){Done();Celebrate(L("Napi műhelyláda","Daily chest","Tageskiste"),loot,tier==0?0xffb378:tier==1?0xc0e6ff:gold,15,ToolLabel(award));}
  return;
 }
 if(page==9){HubTap(a,b);return;}
 if(page==4||page==7||page==8){
 if(b>=94&&b<=165){page=a<239?8:a<461?4:7;return;}
 if(page==8){CityTap(a,b);return;}
 if(page==4&&b>=1015&&b<=1160){page=7;return;}
 if(page==7&&b>=930&&b<=1020){page=9;return;}
 if(page==7&&b>=1040&&b<=1135){page=4;return;}
 }
 if(page==4&&b>=912&&b<=1000&&S.campus<7){
 if(game.Build()){builtUntil=clock+1.4f;Done();Info(L("Új gép","New machine","Neues Gerät")+" • "+Catalog.StationNames[S.language][game.StationAt(S.campus)]);}
 else Info(L("Még több érme vagy teljesítés kell.","Earn more coins or finish more jobs.","Mehr Münzen oder Aufträge nötig."));
 }else if((page==5||page==7)&&a>=455&&a<670){
 int top=page==7?550:280;
 var rows=page==7?eventRows:bonusRows;
 if(b<top||b>=top+rows.Length*120)return;
 int k=rows[(int)((b-top)/120)];
 if(game.Claim(k,Now)){
  Done();
  if(k>=2&&k<=4)Celebrate(L("Heti láda","Weekly chest","Wochenkiste"),"+"+Game.Gold[k]+" ●    +"+Game.Gems[k]+" ◆",k==2?0xffb378:k==3?0xc0e6ff:gold,68);
 }
 }
 }
 void CampaignDraw(){
 if(page==4||page==7||page==8){
 Button(L("Város","City","Stadt"),20,96,212,61,page==8?mint:blue,page==8?ink:white);
 Button(L("Történet","Story","Story"),244,96,212,61,page==4?mint:blue,page==4?ink:white);
 Button(L("Események","Events","Events"),468,96,212,61,page==7?mint:blue,page==7?ink:white);
 if(page==8){DrawCity();return;}
 if(page==4){Campus();return;}
 I(Host,117,302,176);T(Festival,437,238,38,gold);
 T(Pitch,435,299,20);T(S.weekCount+" "+L("eseménypont","event points","Eventpunkte"),433,356,24,mint);
 T(L("Átadás +1 pont    •    Építés +3 pont","Order +1 point    •    Build +3 points","Auftrag +1 Punkt    •    Bau +3 Punkte"),350,436,24);
 long hours=Math.Max(0,((long)S.week*7+4)*24-Now/3600);
 T(L("Heti váltásig","Weekly reset","Wochenwechsel")+"   "+hours+" h",350,492,22,light);
 Button(L("Eseménypályák","Event maps","Eventkarten"),65,932,570,78,mint);
 Button(L("Tovább építek","Back to campus","Weiterbauen"),65,1044,570,76,blue,white);
 }else{
 RewardHeader();if(rewardTab!=0){DrawExtra();return;}
 long secs=86400-Now%86400;
 T(L("Új nap","Next day","Neuer Tag")+"    "+(secs/3600)+" h  "+(secs%3600/60)+" min",350,219,22,light);
 DrawCrate();
 }
 var titles=L("Napi ajándék|Napi rendelések|Bronzláda|Ezüstláda|Aranyláda|Összevonások|Teljes album","Daily gift|Daily orders|Bronze chest|Silver chest|Gold chest|Merges|Full album","Tagesgeschenk|Tagesaufträge|Bronzetruhe|Silbertruhe|Goldtruhe|Fusionen|Volles Album").Split('|');
 var rows=page==7?eventRows:bonusRows;
 for(int row=0;row<rows.Length;row++){
 int k=rows[row];float b=(page==7?550:280)+120*row;B(26,b,648,108,blue);
 T(titles[k],189,b+32,23);int gems=k==0&&game.GiftIndex==6?7:Game.Gems[k];T("+"+game.Prize(k)+" ●"+(gems>0?"   +"+gems+" ◆":""),189,b+75,21,gold);
 T(k==0?(game.GiftIndex+1)+" / 7":Math.Min(game.Progress(k),Game.Goals[k])+" / "+Game.Goals[k],393,b+54,22,light);
 bool ok=game.Claimed(k),can=!ok&&game.Progress(k)>=Game.Goals[k];
 if(can)Button(L("Átvesz","Claim","Abholen"),464,b+19,190,67,mint);
 else T(ok?L("Átvéve","Claimed","Abgeholt"):L("Folyamatban","In progress","Offen"),558,b+54,20,ok?mint:light);
 }
 }
 void Campus(){
 int k=S.campus;var names=Headings();
 T((k+1)+"/8    "+names[k],350,212,32,mint);
 float t=Math.Max(0,builtUntil-clock);
 I(25+k,350,449,370-80*t);
 if(t>0)for(int j=0;j<12;j++){double a=j*Math.PI/6+t;float d=245-60*t;B(342+(float)Math.Cos(a)*d,416+(float)Math.Sin(a)*d,16,16,j%2==0?gold:mint,8);}
 for(int i=0;i<8;i++)B(54+75*i,647,67,10,i<=k?mint:blue,5);
 B(22,685,656,138,blue,28);I(17+k,93,751,121);
 var lines=Story(k).Split('|');T(people[k],403,709,21,gold);T(lines[0],406,751,20);T(lines[1],406,785,20);
 if(k<7){
 T(names[k+1]+"   •   "+R.prices[k]+" ●",350,848,24,gold);
 T(L("Feloldás","Unlock","Freischaltung")+"   •   "+Catalog.StationNames[S.language][game.StationAt(k+1)],350,887,21,mint);
 Button(L("Építés","Build","Bauen")+"    "+Math.Min(S.done,R.milestones[k])+" / "+R.milestones[k]+" "+L("rendelés","jobs","Aufträge"),60,912,580,80,game.CanBuild?mint:blue,game.CanBuild?ink:white);

 }else T(L("Elkészült az informatikai központ!","Campus complete!","IT-Zentrum fertig!"),350,931,30,gold);
 int tier=!game.Claimed(2)?2:!game.Claimed(3)?3:4;
 int next=Game.Goals[tier];
 string hint=game.Claimed(4)?L("Kész","Done","Fertig"):S.weekCount>=next?L("Átvesz","Claim","Abholen"):"+"+Game.Gold[tier]+" ●";
 B(22,1016,656,138,0x44357a,24);I(Host,92,1083,114);
 T(Festival+"     "+Math.Min(next,S.weekCount)+" / "+next,340,1045,24,gold);
 T(Pitch,391,1086,20);
 B(176,1120,340,12,ink,6);
 if(S.weekCount>0)B(176,1120,340*Math.Min(1f,(float)S.weekCount/next),12,mint,6);
 T(hint+"  ›",591,1045,19,mint);
 T(k<7?L("Építés +3","Build +3","Bau +3"):"+1 / "+L("átadás","job","Auftrag"),595,1125,18,gold);
 }
}
}
