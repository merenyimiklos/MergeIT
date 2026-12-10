using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;
public static class EmpireBuild {
 [MenuItem("IT Merge/Prepare")]
 public static void Prepare(){
 PlayerSettings.productName="IT Merge";
 PlayerSettings.bundleVersion="0.2.0";PlayerSettings.Android.bundleVersionCode=2;
 PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown,new[]{AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Launcher.png")},IconKind.Application);
 PlayerSettings.companyName="MergeIT";
 PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
 PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"hu.mergeit.techempire");
 PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;
 PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
 PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
 const string scene="Assets/Workshop.unity";
 if(!File.Exists(scene)){
 var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
 EditorSceneManager.SaveScene(s,scene);EditorSceneManager.CloseScene(s,true);}
 EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scene,true)};
 const string file="Assets/Resources/EmpireConfig.asset";
 if(!File.Exists(file)){
 var cfg=ScriptableObject.CreateInstance<EmpireConfig>();
 cfg.rules=JsonUtility.FromJson<TechEmpire.Rules>(File.ReadAllText("Assets/Resources/Balance.json"));AssetDatabase.CreateAsset(cfg,file);}
 AssetDatabase.SaveAssets();
 }
 [MenuItem("IT Merge/Build Android APK")]
 public static void Apk(){Build(false);}
 [MenuItem("IT Merge/Build Android Bundle")]
 public static void Bundle(){Build(true);}
 static void Build(bool bundle){
 Prepare();Directory.CreateDirectory("Builds");EditorUserBuildSettings.buildAppBundle=bundle;
 var report=BuildPipeline.BuildPlayer(new[]{"Assets/Workshop.unity"},"Builds/ITMerge"+(bundle?".aab":".apk"),BuildTarget.Android,BuildOptions.None);
 if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception(report.summary.result.ToString());
 }
}
