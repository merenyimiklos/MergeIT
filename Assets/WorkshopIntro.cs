using System;
namespace TechEmpire {
public static class Intro {
 public static void Show(Surface p,int stage,float t,string version="0.9.2"){
 p.Box(0,0,700,1240,0x102344,0);
 p.Text("MergeIT",350,170,76,0x52edc3);
 p.Text("T E C H   E M P I R E",350,254,30,0xffcc53);
 float y=568+(float)Math.Sin(t*5)*10;
 if(stage>=2)p.Icon(32,350,613,500);
 p.Icon(15,stage>=2?495:350,y+(stage>=2?172:0),stage>=2?235:355);
 p.Box(90,956,520,34,0x234374,17);
 p.Box(95,961,510*stage/3,24,0x52edc3,12);
 p.Text(stage*100/3+" %",350,1040,32,0xffffff);
 p.Text("v"+version,350,1160,20,0xb6d5f4);
 }
}
}
