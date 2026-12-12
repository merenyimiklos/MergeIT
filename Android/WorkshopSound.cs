using Android.Content;
using Android.Media;
using System.Collections.Generic;
using State = TechEmpire.State;
using MergeIT;

public sealed class WorkshopSound : System.IDisposable {
 readonly MediaPlayer music;
 readonly Dictionary<string,MediaPlayer> cues=new Dictionary<string,MediaPlayer>();
 bool foreground;
 public WorkshopSound(Context context){
  music=MediaPlayer.Create(context,Resource.Raw.workshop);
  if(music!=null)music.Looping=true;
  cues["tap"]=MediaPlayer.Create(context,Resource.Raw.tap);
  cues["produce"]=MediaPlayer.Create(context,Resource.Raw.produce);
  cues["merge"]=MediaPlayer.Create(context,Resource.Raw.merge);
  cues["reward"]=MediaPlayer.Create(context,Resource.Raw.reward);
 }
 public void SetForeground(bool active,State state){
  foreground=active;Apply(state);
  if(!active)foreach(var player in cues.Values)if(player!=null&&player.IsPlaying)player.Pause();
 }
 public void Apply(State state){
  if(music==null||state==null)return;
  float volume=state.musicVolume/100f;music.SetVolume(volume,volume);
  if(foreground&&state.musicOn&&volume>0){if(!music.IsPlaying)music.Start();}
  else if(music.IsPlaying)music.Pause();
 }
 public void Play(string cue,float volume){
  if(!foreground||!cues.TryGetValue(cue,out var player)||player==null)return;
  player.SetVolume(volume,volume);player.SeekTo(0);player.Start();
 }
 public void Dispose(){
  foreach(var player in cues.Values){player?.Release();player?.Dispose();}
  music?.Release();music?.Dispose();
 }
}
