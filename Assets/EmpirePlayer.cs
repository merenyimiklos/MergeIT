using UnityEngine;
using TechEmpire;
public sealed class EmpirePlayer:MonoBehaviour,Surface,TextMetrics {
 WorkshopUI ui;Texture2D atlas,campus,traffic,district,festivals,hardware,stations; AudioSource music,fx; AudioClip[] cues;bool multi;int stage;GUIStyle style;float scale,ox,oy;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Launch(){new GameObject("MergeIT").AddComponent<EmpirePlayer>();}
 System.Collections.IEnumerator Start(){
 Application.targetFrameRate=60;Screen.orientation=ScreenOrientation.Portrait;
 atlas=Resources.Load<Texture2D>("Workshop");
 stage=1;yield return new WaitForSecondsRealtime(.4f);
 campus=Resources.Load<Texture2D>("Campus");traffic=Resources.Load<Texture2D>("Traffic");district=Resources.Load<Texture2D>("District");festivals=Resources.Load<Texture2D>("Festivals");hardware=Resources.Load<Texture2D>("Hardware");stations=Resources.Load<Texture2D>("Stations");stage=2;yield return new WaitForSecondsRealtime(.4f);
 var cfg=Resources.Load<EmpireConfig>("EmpireConfig");
 var rules=cfg==null?JsonUtility.FromJson<Rules>(Resources.Load<TextAsset>("Balance").text):cfg.rules;
 ui=new WorkshopUI(rules,new Saves(Application.persistentDataPath,s=>JsonUtility.ToJson(s),j=>JsonUtility.FromJson<State>(j)),Vibrate);
 music=gameObject.AddComponent<AudioSource>();fx=gameObject.AddComponent<AudioSource>();music.loop=true;
 music.clip=Resources.Load<AudioClip>("Audio/workshop");
 string[] names={"tap","produce","merge","reward"};
 cues=System.Array.ConvertAll(names,name=>Resources.Load<AudioClip>("Audio/"+name));
 ui.Effect=(name,volume)=>{int i=System.Array.IndexOf(names,name);if(i>=0&&cues[i])fx.PlayOneShot(cues[i],volume);};
 ui.AudioChanged=ApplyMusic;ApplyMusic();stage=3;yield return new WaitForSecondsRealtime(.4f);stage=4;
 }
 static void Vibrate(){
 #if UNITY_ANDROID && !UNITY_EDITOR
 Handheld.Vibrate();
 #endif
 }
 void ApplyMusic(){
 if(!music||ui==null)return;
 var s=ui.game.s;music.volume=s.musicVolume/100f;
 if(s.musicOn&&music.volume>0){if(!music.isPlaying){music.UnPause();if(!music.isPlaying)music.Play();}}
 else music.Pause();
 }
 void OnApplicationPause(bool paused){if(paused){ui?.Save();if(music)music.Pause();if(fx)fx.Stop();}else ApplyMusic();}
 void OnApplicationQuit(){ui?.Save();}
 void Update(){
 Rect rect=Screen.safeArea;scale=Mathf.Min(rect.width/700,rect.height/1240);
 ox=rect.center.x-350*scale;oy=Screen.height-rect.center.y-620*scale;
 if(stage<4)return;
 ui.Update(Time.unscaledTime);
 Vector3 pos=Input.mousePosition;
 float a=(pos.x-ox)/scale,b=(Screen.height-pos.y-oy)/scale;
 if(Input.touchCount>=2){
 multi=true;ui.Cancel();var one=Input.GetTouch(0);var two=Input.GetTouch(1);
 Vector2 delta=one.position-two.position,mid=(one.position+two.position)*.5f;
 float old=(delta-one.deltaPosition+two.deltaPosition).magnitude;
 if(old>1)ui.ZoomAt((mid.x-ox)/scale,(Screen.height-mid.y-oy)/scale,delta.magnitude/old);
 return;}
 if(multi){if(Input.touchCount==0)multi=false;return;}
 if(Input.mouseScrollDelta.y!=0)ui.ZoomAt(a,b,Mathf.Pow(1.15f,Input.mouseScrollDelta.y));
 if(Input.GetMouseButtonDown(0))ui.Down(a,b);
 if(Input.GetMouseButton(0))ui.Drag(a,b);
 if(Input.GetMouseButtonUp(0))ui.Up(a,b);
 }
 void OnGUI(){
 if(Event.current.type!=EventType.Repaint||scale<=0)return;
 if(style==null)style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,padding=new RectOffset()};
 Box(0,0,Screen.width,Screen.height,0x102344,0);
 var old=GUI.matrix;GUI.matrix=Matrix4x4.TRS(new Vector3(ox,oy,0),Quaternion.identity,Vector3.one*scale);
 if(stage==4)ui.Draw(this);else if(stage>0)Intro.Show(this,stage,Time.unscaledTime,Application.version);GUI.matrix=old;
 }
 public void BeginMap(){GUI.BeginGroup(new Rect(0,174,700,780));}
 public void EndMap(){GUI.EndGroup();}
 public void Line(float x,float y,float endX,float endY,float width,int color){
 var old=GUI.matrix;var d=new Vector2(endX-x,endY-y);
 GUIUtility.RotateAroundPivot(Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg,new Vector2(x,y));
 Box(x,y-width*.5f,d.magnitude,width,color,0);GUI.matrix=old;
 }
 static Color C(int rgb)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,rgb<0?(byte)(rgb>>24):(byte)255);
 public void Box(float x,float y,float w,float h,int color,float radius)=>GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,C(color),0,radius);
 public float Measure(string s,float size){style.fontSize=Mathf.RoundToInt(size);return style.CalcSize(new GUIContent(s)).x;}
 public void Text(string s,float x,float y,float size,int color){
 style.fontSize=Mathf.RoundToInt(size);style.normal.textColor=C(color);
 GUI.Label(new Rect(x-350,y-size,700,size*2),s,style);
 }
 public void Icon(int id,float x,float y,float size)=>GUI.DrawTextureWithTexCoords(new Rect(x-size/2,y-size/2,size,size),id>96?stations:id>80?hardware:id>64?festivals:id>48?district:id>32?traffic:id>16?campus:atlas,new Rect((id-1)%4*.25f,.75f-(id-1)%16/4*.25f,.25f,.25f));
}
