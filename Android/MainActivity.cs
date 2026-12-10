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
[Activity(Label="IT Merge",MainLauncher=true,ScreenOrientation=ScreenOrientation.Portrait,Theme="@android:style/Theme.Material.NoActionBar",Exported=true)]
public class MainActivity:Activity {
 Table table;
 protected override void OnCreate(Bundle b){
 base.OnCreate(b);table=new Table(this);SetContentView(table);
 table.SetOnApplyWindowInsetsListener(new Insets());
 }
 protected override void OnPause(){table?.ui.Save();base.OnPause();}
 class Insets:Java.Lang.Object,View.IOnApplyWindowInsetsListener {
 public WindowInsets OnApplyWindowInsets(View v,WindowInsets w){
 if(System.OperatingSystem.IsAndroidVersionAtLeast(30)){var i=w.GetInsets(WindowInsets.Type.SystemBars()|WindowInsets.Type.DisplayCutout());v.SetPadding(i.Left,i.Top,i.Right,i.Bottom);}
 return w;
 }}
}
public class Table:View,TechEmpire.Surface {
 public WorkshopUI ui;
 Bitmap atlas;
 Paint paint=new Paint(PaintFlags.AntiAlias|PaintFlags.FilterBitmap);
 Canvas canvas;
 Rect src=new Rect();RectF dst=new RectF();
 float scale=1,ox,oy;
 public Table(Context context):base(context){
 using(var stream=typeof(Table).Assembly.GetManifestResourceStream("workshop.png")){using var memory=new MemoryStream();stream.CopyTo(memory);var data=memory.ToArray();atlas=BitmapFactory.DecodeByteArray(data,0,data.Length);}
 var options=new JsonSerializerOptions{IncludeFields=true};
 using var file=typeof(Table).Assembly.GetManifestResourceStream("balance.json");
 using var reader=new StreamReader(file); var rules=JsonSerializer.Deserialize<Rules>(reader.ReadToEnd(),options);
 var store=new Saves(context.FilesDir.AbsolutePath,s=>JsonSerializer.Serialize(s,options),j=>JsonSerializer.Deserialize<State>(j,options));
 ui=new WorkshopUI(rules,store,()=>PerformHapticFeedback(FeedbackConstants.VirtualKey));
 paint.TextAlign=Paint.Align.Center;paint.SetTypeface(Typeface.DefaultBold);
 }
 protected override void OnDraw(Canvas c){
 canvas=c;c.DrawColor(Col(0x102344));
 scale=System.Math.Min((Width-PaddingLeft-PaddingRight)/700f,(Height-PaddingTop-PaddingBottom)/1240f);
 ox=(Width+PaddingLeft-PaddingRight-700*scale)/2;oy=(Height+PaddingTop-PaddingBottom-1240*scale)/2;
 c.Save();c.Translate(ox,oy);c.Scale(scale,scale);
 ui.Update(SystemClock.UptimeMillis()%100000000/1000f);ui.Draw(this);c.Restore();PostInvalidateOnAnimation();
 }
 public override bool OnTouchEvent(MotionEvent e){
 float a=(e.GetX()-ox)/scale,b=(e.GetY()-oy)/scale;
 switch(e.ActionMasked){
 case MotionEventActions.Down:ui.Down(a,b);break;
 case MotionEventActions.Move:ui.Drag(a,b);break;
 case MotionEventActions.Up:ui.Up(a,b);break;
 case MotionEventActions.Cancel:ui.Cancel();break;}
 return true;
 }
 static Color Col(int rgb)=>new Color(unchecked((int)0xff000000)|rgb);
 public void Box(float x,float y,float w,float h,int color,float r){paint.Color=Col(color);canvas.DrawRoundRect(x,y,x+w,y+h,r,r,paint);}
 public void Text(string s,float x,float y,float size,int color){paint.Color=Col(color);paint.TextSize=size;canvas.DrawText(s,x,y-(paint.Ascent()+paint.Descent())/2,paint);}
 public void Icon(int id,float x,float y,float size){
 int w=atlas.Width/4,h=atlas.Height/4,a=(id-1)%4*w,b=(id-1)/4*h;
 src.Set(a,b,a+w,b+h);dst.Set(x-size/2,y-size/2,x+size/2,y+size/2);canvas.DrawBitmap(atlas,src,dst,paint);
 }
}




