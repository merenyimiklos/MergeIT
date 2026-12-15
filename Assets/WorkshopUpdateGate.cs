namespace TechEmpire {
public sealed class UpdateGate {
 readonly long installed;
 public long Required {get; private set;}
 public bool Checking {get; private set;}=true;
 public bool Blocked=>Checking||Required>installed;
 public UpdateGate(long installed,long remembered){
  this.installed=installed;
  Required=remembered>installed?remembered:0;
 }
 public void Begin(){Checking=true;}
 public void Finish(long offered=0){
  if(offered>installed)Required=offered;
  Checking=false;
 }
}
}
