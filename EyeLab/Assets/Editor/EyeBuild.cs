using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Unity.XR.XREAL;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public static class EyeBuild {
    const string scenePath="Assets/EyeLab.unity";
    [MenuItem("Eye Lab/1 - Szene erstellen")]
    public static void Setup(){
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath)==null){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            var cam=new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag="MainCamera"; cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=Color.black; cam.nearClipPlane=.05f;
            var hud=cam.gameObject.AddComponent<EyeHud>();
            hud.surface=new Material(Shader.Find("Unlit/Texture"));
            AssetDatabase.CreateAsset(hud.surface,"Assets/Surface.mat");
            EditorSceneManager.SaveScene(scene,scenePath);
        }else EditorSceneManager.OpenScene(scenePath);
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.eyelab.xrhud");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel29;
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{GraphicsDeviceType.OpenGLES3});
        AssetDatabase.SaveAssets();
    }
    [MenuItem("Eye Lab/2 - Android APK bauen")]
    public static void Build(){
        if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)
            throw new BuildFailedException("Zuerst in Build Profiles auf Android wechseln.");
        if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath))
            throw new BuildFailedException("Zuerst die Szene über das Menü Eye Lab erstellen.");
        if(!AssetDatabase.IsValidFolder("Assets/XR")) AssetDatabase.CreateFolder("Assets","XR");
        var group=BuildTargetGroup.Android;
        var key=UnityEngine.XR.Management.XRGeneralSettings.settingsKey;
        if(!EditorBuildSettings.TryGetConfigObject(key,out XRGeneralSettingsPerBuildTarget targets) || !targets){
            const string path="Assets/XR/XRGeneralSettingsPerBuildTarget.asset";
            targets=AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(path);
            if(!targets){
                targets=ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(targets,path);
            }
            EditorBuildSettings.AddConfigObject(key,targets,true);
        }
        if(!targets.HasManagerSettingsForBuildTarget(group)) targets.CreateDefaultManagerSettingsForBuildTarget(group);
        var xr=targets.SettingsForBuildTarget(group);
        xr.InitManagerOnStart=true;
        EditorUtility.SetDirty(xr);
        EditorUtility.SetDirty(targets);
        var settings=AssetDatabase.LoadAssetAtPath<XREALSettings>("Assets/XR/Settings/XREALSettings.asset");
        if(settings) EditorBuildSettings.AddConfigObject(XREALSettings.k_SettingsKey,settings,true);
        if(!xr || !xr.Manager || !XRPackageMetadataStore.AssignLoader(xr.Manager,typeof(XREALXRLoader).FullName,group))
            throw new BuildFailedException("XR Plug-in Management > Android > XREAL aktivieren.");
        var cfg=XREALSettings.GetSettings();
        if(!cfg) throw new BuildFailedException("XREAL Settings in Project Settings öffnen.");
        cfg.InitialTrackingType=TrackingType.MODE_6DOF;
        if(!cfg.AddtionalPermissions.Contains("CAMERA"))
            cfg.AddtionalPermissions.Add("CAMERA");
        EditorUtility.SetDirty(cfg); AssetDatabase.SaveAssets();
        EditorUserBuildSettings.buildAppBundle=false;
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scenePath,true)};
        System.IO.Directory.CreateDirectory("Build");
        var report=BuildPipeline.BuildPlayer(new[]{scenePath},"Build/EyeLab.apk",BuildTarget.Android,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("Build fehlgeschlagen");
    }
}
