using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
namespace TechEmpire {
public partial class Saves {
 const string Header="MergeIT/1\n";
 public const int Limit=262144;
 static string Digest(byte[] bytes){
#if ANDROID
  using(var sha=Java.Security.MessageDigest.GetInstance("SHA-256"))return Convert.ToBase64String(sha.Digest(bytes));
#else
  using(var sha=SHA256.Create())return Convert.ToBase64String(sha.ComputeHash(bytes));
#endif
 }
 public byte[] Export(Game game){
  var json=encode(game.s);
  return Encoding.UTF8.GetBytes(Header+Digest(Encoding.UTF8.GetBytes(json))+"\n"+json);
 }
 public Game Preview(Rules rules,byte[] bytes,long now){
  if(bytes==null||bytes.Length>Limit)throw new InvalidDataException();
  var data=Encoding.UTF8.GetString(bytes);
  int pos=data.IndexOf('\n',Header.Length);
  if(!data.StartsWith(Header,StringComparison.Ordinal)||pos!=Header.Length+44)throw new InvalidDataException();
  var json=data.Substring(pos+1);
  if(Digest(Encoding.UTF8.GetBytes(json))!=data.Substring(Header.Length,44))throw new InvalidDataException();
  State s=decode(json);var g=new Game(rules,now);
  if(s==null||(s.version!=6&&s.version!=7&&s.version!=8)||!g.Valid(s)||s.xp<0||s.rareMask<0||s.rareMask>255||s.spinSlot<0||s.spinSlot>=8||
     s.reserve<0||s.crateTier<0||s.crateTier>3||s.paidLevel<0||s.paidLevel>100||s.weekClaims<0||s.weekClaims>15)
   throw new InvalidDataException();
  g.s=s;if(s.version<7)g.InitEvolution();if(s.version<8)g.InitTools();g.SyncWorkshop();g.Tick(now);return g;
 }
 public bool HasPrevious=>File.Exists(path+".previous");
 public Game Previous(Rules rules,long now)=>Preview(rules,File.ReadAllBytes(path+".previous"),now);
 public void Restore(Game current,Game candidate){
  var bytes=Export(current);
  File.WriteAllBytes(path+".previous",bytes);
  Save(candidate);
 }
}
public partial class WorkshopUI {
 public Action Cloud;
 public void RestoreBackup(Game next){
  if(Practicing||Guiding||AlertsOpen)throw new InvalidOperationException();
  saves.Restore(game,next);
  game=next;ResetView();rewardTab=0;celebrating=false;spinning=false;
  InitGuide(true);AudioChanged?.Invoke();
 }
}
}
