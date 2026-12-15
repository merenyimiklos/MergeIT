using System;
namespace TechEmpire {
public interface TextMetrics {
 float Measure(string text,float size);
}
public static class Wallet {
 // Each renderer measures the actual typeface. Icons share the text baseline.
 public static void Label(Surface p,string text,float x,float y,float size,int color){
  if(text.IndexOf('●')<0&&text.IndexOf('⚡')<0&&text.IndexOf('◆')<0){p.Text(text,x,y,size,color);return;}
  var metrics=p as TextMetrics;
  float width=0;
  for(int pass=0;pass<2;pass++){
   int start=0;
   float cursor=x-width/2;
   for(int i=0;i<=text.Length;i++){
    if(i<text.Length&&text[i]!='●'&&text[i]!='⚡'&&text[i]!='◆')continue;
    if(i>start){
     string part=text.Substring(start,i-start);
     float w=metrics==null?part.Length*size*.56f:metrics.Measure(part,size);
     if(pass==0)width+=w;
     else{p.Text(part,cursor+w/2,y,size,color);cursor+=w;}
    }
    if(i<text.Length){
     float w=size*1.12f;
     if(pass==0)width+=w;
     else{
      if(text[i]=='◆')Gem(p,cursor+w/2,y,size*1.08f);
      else Mark(p,text[i]=='⚡',cursor+w/2,y,size*1.04f);
      cursor+=w;
     }
    }
    start=i+1;
   }
  }
 }
 public static void Gem(Surface p,float x,float y,float d){
  float u=d/32;
  void Edge(float a,float b,float c,float e,float w,int rgb)=>p.Line(x+a*u,y+b*u,x+c*u,y+e*u,w*u,rgb);
  // A brilliant cut with a pale crown, three tapered facets and a glint.
  for(int row=0;row<=24;row++){
   float h=row-11, k=row<8?row/8f:(24-row)/16f;
   float outer=row<8?8+6*k:14*k;
   Edge(-outer,h,outer,h,3.8f,0x43196e);
  }
  for(int row=0;row<=24;row++){
   float h=row-11, k=row<8?row/8f:(24-row)/16f;
   float outer=row<8?8+6*k:14*k;
   Edge(-outer,h,outer,h,1.65f,row<8?0xdb85ff:0x8231ed);
   Edge(-outer,h,0,h,1.65f,row<8?0xffceff:0xf16efc);
   Edge(-6*k,h,6*k,h,1.65f,row<8?0xffefff:0xbd45ff);
  }
  Edge(-14,-3,14,-3,1.4f,0xffcbff);
  Edge(-6,-3,0,13,1.1f,0xffadff);
  Edge(-8,-11,8,-11,1.6f,0xffe6ff);
  Edge(-8,-8,-8,0,2,0xffffff);Edge(-12,-4,-4,-4,2,0xffffff);
 }
 public static void Mark(Surface p,bool bolt,float x,float y,float d){
  float u=d/32;
  void Coin(float dy,float r,int c)=>p.Box(x-r*u,y+(dy-r)*u,r*2*u,r*2*u,c,r*u);
  void Stroke(float a,float b,float c,float e,float w,int rgb)=>p.Line(x+a*u,y+b*u,x+c*u,y+e*u,w*u,rgb);
  if(!bolt){
   Coin(1,15.5f,0x63280b);Coin(1,14,0xc45c09);Coin(-1,14,0xffdb56);
   Coin(-1,11,0xdf800b);Coin(0,9.5f,0xffad15);
   const int stamp=0x9b4900;
   Stroke(-5,5,-5,-6,3,stamp);Stroke(-6,-5,1,1,3,stamp);
   Stroke(-1,1,6,-5,3,stamp);Stroke(5,-6,5,5,3,stamp);
   Stroke(-10,-8,-5,-12,2.4f,0xfff7bc);Coin(-12,1,0xfff9cd);
   return;
  }
  // Two overlapping wedges, with a dark edge for light reward buttons.
  for(int layer=0;layer<2;layer++){
   float pad=layer==0?1.6f:0;
   for(int j=0;j<16;j++){
    float a=j/15f;
    Stroke(-2-9*a-pad,-14+j,8-8*a+pad,-14+j,1.8f+pad,layer==0?0x843500:0xffe552);
    Stroke(-1-6*a-pad,-2+j,11-18*a+pad,-2+j,1.8f+pad,layer==0?0x843500:0xffb419);
   }
  }
  Stroke(-1,-13,6,-13,2,0xffffdc);Stroke(-1,-13,-8,-2,2,0xfffaad);
 }
}
}
