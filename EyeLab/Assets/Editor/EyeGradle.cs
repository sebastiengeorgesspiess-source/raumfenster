#if UNITY_ANDROID
using UnityEditor.Android;
using System.IO;
public sealed class EyeGradle : IPostGenerateGradleAndroidProject {
    public int callbackOrder => 9999;
    public void OnPostGenerateGradleAndroidProject(string path) {
        // XREAL 3.1.0 ships nr_loader and nr_common under nrsdk.pack.
        var file=Path.Combine(Directory.GetParent(path).FullName,"gradle.properties");
        if(!File.Exists(file)) throw new FileNotFoundException(file);
        const string flag="android.uniquePackageNames=false";
        if(!File.ReadAllText(file).Contains(flag)) File.AppendAllText(file,"\n"+flag+"\n");
    }
}
#endif
