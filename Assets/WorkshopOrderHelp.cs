using System;
using System.Linq;
namespace TechEmpire {
public partial class WorkshopUI {
 int helpItem=-1;
 public int OpenHelp=>helpItem;
 public bool OnBoard=>page==0;
 void OrderTap(int index,float local,float y){
 var needs=game.Items(index);
 int column=(int)((local-96)/74);
 if(local<90){customer=index;helpItem=0;return;}
 if(y>=95&&y<171&&local>=93&&column>=0&&column<needs.Length){
 customer=index;helpItem=needs[column];return;
 }
 int recipe=game.Job(index);
 if(game.Deliver(index,Now)){
 helpItem=-1;Done();Info(people[index]+"   +"+game.Coins(recipe)+" ●   +"+game.Experience(recipe)+" XP");
 }else{
 customer=index;helpItem=0;
 }
 }
 void DrawHelp(){
 B(28,253,644,395,0x0b1934,24);B(28,245,644,395,blue,24);
 B(593,261,60,55,ink);T("×",623,288,32);
 if(helpItem==0){
 I(17+customer,86,290,73);T(people[customer]+"   •   "+L("Rendelés","Order","Auftrag"),337,288,27,mint);
 var req=game.Items(customer);var ids=game.Match(customer);
 for(int j=0;j<req.Length;j++){
 float b=340+90*j;B(52,b,596,79,ink);
 I(req[j],103,b+39,69);T(Name(req[j]),320,b+39,23);
 T(ids[j]>=0?"OK":L("Hiányzik","Missing","Fehlt"),550,b+39,19,ids[j]>=0?mint:gold);
 }
 T(L("Koppints a tárgyra a receptért!","Tap an item for its recipe.","Tippe auf ein Teil für Details."),350,619,18,light);return;
 }
 int tier=(helpItem-1)%4+1,source=helpItem>8?14:13,first=helpItem-tier+1;
 T(Name(helpItem)+"   •   "+tier+"/4",317,290,27,mint);
 I(source,99,385,95);T(Name(source),297,374,21);
 T((1<<(tier-1))+" × "+Name(first),320,407,20,gold);
 I(helpItem,571,384,100);
 B(50,455,600,108,ink);
 if(tier==1){
 I(source,210,508,86);T("›",350,507,43,mint);I(helpItem,490,508,86);
 }else{
 I(helpItem-1,132,509,84);T("+",225,509,32,mint);I(helpItem-1,319,509,84);
 T("=",424,509,33,mint);I(helpItem,540,509,90);
 }
 T(tier==1?L("Koppints a ládára a táblán!","Tap the crate on the board.","Tippe auf die Kiste."):
 "2 × "+Name(helpItem-1)+"  =  "+Name(helpItem),350,599,22,white);
 }
}
}
