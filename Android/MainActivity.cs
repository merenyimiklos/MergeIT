using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.OS;
using Android.Views;
using System.IO;
using System.Text.Json;
using TechEmpire;
[assembly:UsesPermission(Android.Manifest.Permission.Vibrate)]
#if !PLAY_GAMES
[assembly:Application(Label="MergeIT",Icon="@mipmap/mergeit",RoundIcon="@mipmap/mergeit")]
#endif
[Activity(Icon="@mipmap/mergeit",Label="MergeIT",MainLauncher=true,ScreenOrientation=ScreenOrientation.Portrait,Theme="@android:style/Theme.Material.NoActionBar",Exported=true)]
public partial class MainActivity:Activity {
 Table table;
 protected override void OnCreate(Bundle b){
 base.OnCreate(b);InitUpdates();table=new Table(this);SetContentView(table);
 table.SetOnApplyWindowInsetsListener(new Insets());
 }
 protected override void OnResume(){base.OnResume();Reminders.Cancel(this);ResumeUpdates();table?.AudioFocus(!Locked);}
 protected override void OnStop(){if(!IsChangingConfigurations)Reminders.Schedule(this,table?.ui?.LiveGame);base.OnStop();}
 protected override void OnDestroy(){table?.sound?.Dispose();base.OnDestroy();}
 protected override void OnPause(){resumed=false;table?.AudioFocus(false);table?.ui?.Save();base.OnPause();}
 class Insets:Java.Lang.Object,View.IOnApplyWindowInsetsListener {
 public WindowInsets OnApplyWindowInsets(View v,WindowInsets w){
 if(System.OperatingSystem.IsAndroidVersionAtLeast(30)){var i=w.GetInsets(WindowInsets.Type.SystemBars()|WindowInsets.Type.DisplayCutout());v.SetPadding(i.Left,i.Top,i.Right,i.Bottom);}
 return w;
 }}
}
public class Table:View,TechEmpire.Surface,TechEmpire.TextMetrics,TechEmpire.SoftFocus {
 public WorkshopUI ui;
 Bitmap atlas,campus,traffic,district,festivals,hardware,stations;
 public WorkshopSound sound;
 bool active;
 public void AudioFocus(bool value){active=value;sound?.SetForeground(active,ui?.game.s);}
 bool multi;float distance;
 int stage;long next;
 Paint paint=new Paint(PaintFlags.AntiAlias|PaintFlags.FilterBitmap);
 Canvas canvas,blurCanvas;
 Bitmap blurred;
 public void Fog(float x,float y,float width,float height){
  if(blurred==null)return;
  canvas.Save();
  canvas.ClipOutRect(x,y,x+width,y+height);
  dst.Set(0,0,700,1240);
  canvas.DrawBitmap(blurred,null,dst,paint);canvas.Restore();
 }
 Rect src=new Rect();RectF dst=new RectF();
 float scale=1,ox,oy;
 public Table(Context context):base(context){
 paint.TextAlign=Paint.Align.Center;paint.SetTypeface(Typeface.DefaultBold);
 }
 Bitmap LoadAtlas(string name){
 using var stream=typeof(Table).Assembly.GetManifestResourceStream(name);
 using var memory=new MemoryStream();stream.CopyTo(memory);var data=memory.ToArray();
 return BitmapFactory.DecodeByteArray(data,0,data.Length);
 }
 void Step(){
 if(stage==0)atlas=LoadAtlas("workshop.png");
 if(stage==1){campus=LoadAtlas("campus.png");traffic=LoadAtlas("traffic.png");district=LoadAtlas("district.png");festivals=LoadAtlas("festivals.png");hardware=LoadAtlas("hardware.png");stations=LoadAtlas("stations.png");}
 if(stage==2){
 var context=Context;
 var options=new JsonSerializerOptions{IncludeFields=true};
 using var file=typeof(Table).Assembly.GetManifestResourceStream("balance.json");
 using var reader=new StreamReader(file); var rules=JsonSerializer.Deserialize<Rules>(reader.ReadToEnd(),options);
 var store=new Saves(context.FilesDir.AbsolutePath,s=>JsonSerializer.Serialize(s,options),j=>JsonSerializer.Deserialize<State>(j,options));
 ui=new WorkshopUI(rules,store,()=>PerformHapticFeedback(FeedbackConstants.VirtualKey));
 var activity=(MainActivity)context;
 ui.Notifications=activity.NotificationOptions;ui.ApplyAlerts=activity.ApplyAlerts;ui.Privacy=activity.ShowPrivacy;ui.Cloud=activity.CloudMenu;
 sound=new WorkshopSound(Context);
 ui.Effect=sound.Play;
 ui.AudioChanged=()=>sound.Apply(ui.game.s);
 AudioFocus(active);
 }
 stage++;next=SystemClock.UptimeMillis()+400;
 }
 protected override void OnDraw(Canvas c){
 canvas=c;c.DrawColor(Col(0x102344));
 scale=System.Math.Min((Width-PaddingLeft-PaddingRight)/700f,(Height-PaddingTop-PaddingBottom)/1240f);
 ox=(Width+PaddingLeft-PaddingRight-700*scale)/2;oy=(Height+PaddingTop-PaddingBottom-1240*scale)/2;
 c.Save();c.Translate(ox,oy);c.Scale(scale,scale);
 long ms=SystemClock.UptimeMillis();
 if(stage<3&&ms>=next)Step();
 var host=(MainActivity)Context;
 if(stage<3||ms<next||host.Locked)host.UpdateScreen(this,stage,ms%1000000/1000f);
 else{
  if(active)host.Prompt();
  ui.Update(ms%100000000/1000f);
  if(ui.Guiding||ui.AlertsOpen){
   if(blurred==null){
    blurred=Bitmap.CreateBitmap(140,248,Bitmap.Config.Argb8888);
    blurCanvas=new Canvas(blurred);blurCanvas.Scale(.2f,.2f);
   }
   canvas=blurCanvas;ui.DrawScene(this);canvas=c;
  }
  ui.Draw(this);
 }c.Restore();PostInvalidateOnAnimation();
 }
 public override bool OnTouchEvent(MotionEvent e){
 if(ui==null||SystemClock.UptimeMillis()<next)return true;
 float a=(e.GetX()-ox)/scale,b=(e.GetY()-oy)/scale;
 var host=(MainActivity)Context;
 if(host.Locked){if(e.ActionMasked==MotionEventActions.Up)host.UpdateTap(a,b);return true;}
 if(e.ActionMasked==MotionEventActions.Down)multi=false;
 if(e.PointerCount>=2){
 float dx=e.GetX(1)-e.GetX(0),dy=e.GetY(1)-e.GetY(0);
 float d=(float)System.Math.Sqrt(dx*dx+dy*dy);
 if(!multi){ui.Cancel();multi=true;distance=d;}
 if(e.ActionMasked==MotionEventActions.Move&&distance>1&&d>1){
 ui.ZoomAt(a+dx/(2*scale),b+dy/(2*scale),d/distance);distance=d;}
 return true;
 }
 if(multi)return true;
 switch(e.ActionMasked){
 case MotionEventActions.Down:ui.Down(a,b);break;
 case MotionEventActions.Move:ui.Drag(a,b);break;
 case MotionEventActions.Up:ui.Up(a,b);break;
 case MotionEventActions.Cancel:ui.Cancel();break;}
 return true;
 }
 public void BeginMap(){canvas.Save();canvas.Translate(0,174);canvas.ClipRect(0,0,700,780);}
 public void EndMap(){canvas.Restore();}
 public void Line(float x,float y,float endX,float endY,float width,int color){
 paint.Color=Col(color);paint.StrokeWidth=width;canvas.DrawLine(x,y,endX,endY,paint);
 }
 static Color Col(int rgb)=>new Color(rgb<0?rgb:unchecked((int)0xff000000)|rgb);
 public void Box(float x,float y,float w,float h,int color,float r){paint.Color=Col(color);canvas.DrawRoundRect(x,y,x+w,y+h,r,r,paint);}
 public float Measure(string s,float size){paint.TextSize=size;return paint.MeasureText(s);}
 public void Text(string s,float x,float y,float size,int color){paint.Color=Col(color);paint.TextSize=size;canvas.DrawText(s,x,y-(paint.Ascent()+paint.Descent())/2,paint);}
 public void Icon(int id,float x,float y,float size){
 var sheet=id>96?stations:id>80?hardware:id>64?festivals:id>48?district:id>32?traffic:id>16?campus:atlas;
 id=(id-1)%16+1;
 int w=sheet.Width/4,h=sheet.Height/4,a=(id-1)%4*w,b=(id-1)/4*h;
 src.Set(a,b,a+w,b+h);dst.Set(x-size/2,y-size/2,x+size/2,y+size/2);canvas.DrawBitmap(sheet,src,dst,paint);
 }
}
