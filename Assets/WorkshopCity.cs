using System;
using System.Linq;
namespace TechEmpire {
public partial class Game {
 // Each occupied lot stores 1 + type * 4 + zero-based tier, matching the district atlas.
 public static bool ValidPlots(int[] lots)=>lots?.Length==8&&lots.All(v=>v>=0&&v<=16)&&
  Enumerable.Range(0,4).All(t=>lots.Count(v=>v>0&&(v-1)/4==t)<=2);
 public int CountType(int type){
 int n=0;foreach(int v in s.plots)if(v>0&&(v-1)/4==type)n++;return n;
 }
 public int Power(int type){
 int n=0;foreach(int v in s.plots)if(v>0&&(v-1)/4==type)n+=1+(v-1)%4;return n;
 }
 public int EnergyInterval=>Math.Max(1,r.seconds-Power(3)*5);
 public int Cooldown=>Math.Max(1,r.cooldown-Power(2)*2);
 public int Coins(int recipe)=>BaseCoins(recipe)+Power(0)*2+Relics;
 public int Experience(int recipe)=>BaseXP(recipe)+Power(1);
 public int PlotPrice(int lot,int type){
 if(lot<0||lot>=8||type<0||type>=4)return -1;
 int value=s.plots[lot];
 if(value==0)return CountType(type)<2?r.plotCosts[0]:-1;
 if((value-1)/4!=type||value%4==0)return -1;
 return r.plotCosts[value%4];
 }
 public bool Develop(int lot,int type,long now){
 int cost=PlotPrice(lot,type);
 if(cost<0||s.gold<cost)return false;
 Tick(now);undo=-1;s.gold-=cost;s.weekCount+=3;
 s.plots[lot]=s.plots[lot]==0?1+type*4:s.plots[lot]+1;
 return true;
 }
}
public partial class WorkshopUI {
 const float MapTop=174,MapHeight=780,DX=191,DY=110;
 // Coordinates in the two diagonal street axes.
 static readonly int[] U={-1,0,1,1,-2,0,2,-1},V={0,-1,0,1,-1,1,1,2};
 float cx,cy,panX,panY,zoom=.92f,construction;
 bool mapDrag,mapMoved;
 int lot=-1,kind,lastLot=-1;
 public float MapZoom=>zoom;
 public float MapX=>cx;
 public float MapY=>cy;
 public int SelectedPlot=>lot;
 static float Clamp(float v,float low,float high)=>Math.Min(high,Math.Max(low,v));
 float SX(float u,float v)=>350+((u-v)*DX-cx)*zoom;
 float SY(float u,float v)=>409+((u+v)*DY-cy)*zoom;
 void Limit(){
 float u=Clamp((cx/DX+cy/DY)*.5f,-2.15f,2.15f);
 float v=Clamp((cy/DY-cx/DX)*.5f,-2.15f,2.15f);
 cx=(u-v)*DX;cy=(u+v)*DY;
 }
 public void ZoomAt(float a,float b,float ratio){
 if(Guiding||AlertsOpen)return;
 ZoomMap(a,b,ratio);
 }
 void ZoomMap(float a,float b,float ratio){
 if(page!=8||a<0||a>700||b<MapTop||b>MapTop+MapHeight||ratio<=0||float.IsNaN(ratio))return;
 float z=Clamp(zoom*ratio,.55f,1.85f);
 cx+=(a-350)*(1/zoom-1/z);cy+=(b-MapTop-409)*(1/zoom-1/z);
 zoom=z;Limit();
 }
 void StartMap(float a,float b){
 mapDrag=page==8&&a>=0&&a<700&&b>=MapTop&&b<MapTop+MapHeight;
 mapMoved=false;panX=cx;panY=cy;
 }
 void PanMap(float a,float b){
 if(Math.Abs(a-startX)+Math.Abs(b-startY)>12)mapMoved=true;
 if(!mapMoved)return;
 cx=panX+(startX-a)/zoom;cy=panY+(startY-b)/zoom;Limit();
 }
 string TypeName(int t)=>L("Szaküzlet|Adótorony|Robotlabor|Erőmű","Store|Radio tower|Robot lab|Power plant","Laden|Funkturm|Robotiklabor|Kraftwerk").Split('|')[t];
 string Benefit(int t)=>L("+2 érme rendelésenként|+1 XP rendelésenként|Ládatöltés 2 mp-cel gyorsabb|Energia 5 mp-cel gyorsabban",
 "+2 coins per order|+1 XP per order|Crates recharge 2s faster|Energy recovers 5s faster",
 "+2 Münzen pro Auftrag|+1 XP pro Auftrag|Kisten laden 2 s schneller|Energie 5 s schneller").Split('|')[t];
 void CityTap(float a,float b){
 if(a<0||a>700)return;
 if(b>=MapTop&&b<MapTop+MapHeight){
 float y=b-MapTop;
 if(y<90&&a>=448){if(a<530)ZoomMap(350,583,.8f);else if(a<610)ZoomMap(350,583,1.25f);else{cx=cy=0;zoom=.92f;lot=-1;}return;}
 if(y<82&&a<245){page=9;return;}
 if(Math.Abs(a-SX(-1,-1))<=Math.Max(80,90*zoom)&&Math.Abs(y-SY(-1,-1)+58*zoom)<100*zoom+15){page=9;return;}
 float best=1.1f;int found=-1;
 for(int i=0;i<8;i++){
 float dx=(a-SX(U[i],V[i]))/(117*zoom),dy=(y-SY(U[i],V[i])+32*zoom)/(85*zoom);
 float score=dx*dx+dy*dy;if(score<best){best=score;found=i;}
 }
 lot=found;
 if(lot>=0){
 int code=S.plots[lot];kind=code==0?0:(code-1)/4;
 while(code==0&&kind<3&&game.CountType(kind)>=2)kind++;
 }else if(Math.Abs(a-SX(0,0))<98*zoom&&Math.Abs(y-SY(0,0)+42*zoom)<100*zoom)page=4;
 return;
 }
 if(b<970||b>1155)return;
 if(lot<0){
 if(b<1070)return;
 if(a>425){page=4;return;}
 for(int j=0;j<8;j++)if(S.plots[j]==0||S.plots[j]%4!=0){
 lot=j;kind=S.plots[j]==0?0:(S.plots[j]-1)/4;
 while(S.plots[j]==0&&kind<3&&game.CountType(kind)>=2)kind++;
 cx=(U[j]-V[j])*DX;cy=(U[j]+V[j])*DY;return;}
 return;
 }
 if(a>604&&b<1042){lot=-1;return;}
 if(b<1040&&S.plots[lot]==0){if(a<105)kind=(kind+3)%4;else if(a>485)kind=(kind+1)%4;return;}
 if(b>=1050&&a>=385){
 if(game.Develop(lot,kind,Now)){lastLot=lot;construction=clock+1.25f;Done();Info("+3   "+Festival);}
 else if(game.PlotPrice(lot,kind)>=0)Info(L("Nincs elég érme.","Not enough coins.","Nicht genug Münzen."));
 }
 }
 void Street(float u,float v,float u2,float v2,float width,int color){
 p.Line(SX(u,v),SY(u,v),SX(u2,v2),SY(u2,v2),width*zoom,color);
 }
 void Roads(){
 B(0,0,700,780,0x82c981,0);
 for(int layer=0;layer<3;layer++){
 float w=layer==0?94:layer==1?85:55;int color=layer==0?0x5ca475:layer==1?0xe0e4cf:0x708499;
 for(float i=-2.5f;i<=2.5f;i++){
 Street(-2.5f,i,2.5f,i,w,color);Street(i,-2.5f,i,2.5f,w,color);}
 }
 for(float i=-2.5f;i<=2.5f;i++)for(float j=-2;j<=2;j++){
 if(Math.Abs(SX(i,j)-350)<350+125*zoom&&Math.Abs(SY(i,j)-390)<390+90*zoom)
 for(float k=-.27f;k<.31f;k+=.27f)Street(i,j+k-.055f,i,j+k+.055f,2.8f,0xf6efcf);
 if(Math.Abs(SX(j,i)-350)<350+125*zoom&&Math.Abs(SY(j,i)-390)<390+90*zoom)
 for(float k=-.27f;k<.31f;k+=.27f)Street(j+k-.055f,i,j+k+.055f,i,2.8f,0xf6efcf);
 }
 }
 struct Sprite {public float x,y,size,depth;public int id;}
 readonly Sprite[] sprites=new Sprite[240];int used;
 void Add(int id,float u,float v,float size,float lift=0){
 float x=SX(u,v),y=SY(u,v)-lift*zoom,w=size*zoom;
 if(x+w/2<0||x-w/2>700||y+w/2<0||y-w/2>780)return;
 var item=new Sprite{id=id,x=x,y=y,size=w,depth=SY(u,v)};
 int j=used++;while(j>0&&sprites[j-1].depth>item.depth){sprites[j]=sprites[j-1];j--;}sprites[j]=item;
 }
 void Traffic(){
 // Closed street loops. Each quadrant has its own direction-specific car.
 for(int i=0;i<36;i++){
 bool car=i<12,bot=i>=26;float radius=.5f+i%3;
 float lane=car?.052f:.19f;
 float r=radius+(i%2==0?lane:-lane);
 float speed=car?.57f:bot?.31f:.18f;
 float travel=(clock*speed/(2*r)+i*.733f)%4;
 int leg=(int)travel;float d=(travel-leg)*2*r-r;
 float u=leg==0?d:leg==1?r:leg==2?-d:-r;
 float v=leg==0?-r:leg==1?d:leg==2?r:-d;
 int id=car?(leg==0?33:leg==1?34:leg==2?36:35):bot?41+i%2:37+i%4;
 Add(id,u,v,car?65:bot?42:46,car?8:bot?14:19+2*(float)Math.Sin(clock*10+i));
 }
 }
 void DrawCity(){
 p.BeginMap();Roads();used=0;
 for(int i=-4;i<=4;i++)for(int j=-4;j<=4;j++){
 if(i==0&&j==0){Add(25+S.campus,0,0,200,53);continue;}
 if(i==-1&&j==-1){Add(45,i,j,159,40);continue;}
 int plot=-1;
 for(int n=0;n<8;n++)if(U[n]==i&&V[n]==j)plot=n;
 if(plot>=0){
 int v=S.plots[plot];float t=plot==lastLot?Math.Max(0,construction-clock):0;
 Add(v==0?46:48+v,i,j,v==0?108:180-t*52,v==0?12:46);
 if(v>0)Add(43,i+.20f,j-.26f,54,10);
 }else if(Math.Abs(i)>2||Math.Abs(j)>2){
 Add((i+j)%2==0?43:48,i,j,160,40);Add(43,i+.37f,j+.1f,103,23);
 }else{
 Add((i+j)%3==0?44:47,i,j,117,20);Add((i-j)%2==0?43:48,i-.24f,j+.13f,86,20);
 }
 }
 Traffic();
 for(int i=0;i<used;i++){var o=sprites[i];I(o.id,o.x,o.y,o.size);}
 for(int i=0;i<8;i++){
 float x=SX(U[i],V[i]),y=SY(U[i],V[i])+40*zoom;
 int val=S.plots[i];bool active=lot==i;
 B(x-25,y-17,50,34,active?gold:ink,13);
 T(val==0?"+":(1+(val-1)%4)+"/4",x,y,18,active?ink:val==0?mint:white);
 }
 float ex=SX(-1,-1),ey=SY(-1,-1)-114*zoom+(float)Math.Sin(clock*3)*4;
 B(ex-82,ey-20,164,40,0x6034a0,16);T(L("Pályák","Play","Spielen")+"  ›",ex,ey,20,gold);
 B(SX(0,0)-52,SY(0,0)+23*zoom,104,33,ink,12);T("Auróra",SX(0,0),SY(0,0)+23*zoom+16,18,mint);
 B(12,13,227,63,0x44357a);I(Host,45,43,54);T(Festival,151,33,19,gold);
 T(S.weekCount+" "+L("pont","points","Punkte")+"  ›",151,57,16,white);
 Button("−",452,14,70,56,ink,white);Button("+",531,14,70,56,ink,white);
 Button("⌂",610,14,74,56,ink,mint);
 B(14,718,100,46,ink);T((int)Math.Round(zoom*100)+"%",64,741,20);
 p.EndMap();PlotPanel();
 }
 void PlotPanel(){
 B(14,968,672,189,blue,24);
 if(lot<0){
 T(L("Auróra város","Aurora City","Aurora Stadt")+"    •    "+S.plots.Count(v=>v>0)+" / 8",350,1001,29,mint);
 T(L("Húzd a térképet, vagy koppints egy telekre!","Drag the map or tap a lot.","Karte ziehen oder Grundstück antippen."),350,1043,21);
 Button(L("Telek keresése","Find a lot","Grundstück"),39,1073,370,60,mint);
 Button(L("Történet","Story","Story"),437,1073,220,60,gold);return;
 }
 int code=S.plots[lot],level=code==0?0:(code-1)%4+1,cost=game.PlotPrice(lot,kind);
 if(code==0){Button("‹",31,979,64,52,ink,white);Button("›",506,979,64,52,ink,white);}
 T(TypeName(kind)+"   "+level+"/4",303,1006,25,mint);
 Button("×",604,979,62,52,ink,white);
 I(49+kind*4+Math.Min(level,3),67,1095,80);
 T(level==4?L("Elért bónusz szintenként","Bonus per level","Bonus pro Stufe"):L("Szintenként","Per level","Pro Stufe"),243,1072,17,light);
 T(Benefit(kind),243,1108,17);
 if(cost<0)T(level==4?"MAX":L("Már van kettő","Limit reached","Limit erreicht"),529,1094,21,gold);
 else Button((level==0?L("Építés","Build","Bauen"):L("Fejlesztés","Upgrade","Ausbau"))+"  "+cost+" ●",390,1056,276,75,S.gold>=cost?gold:ink,S.gold>=cost?ink:white);
 }
}
}
