using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace Hourmorrow.Editor
{
    public static class WindowsBuild
    {
        [MenuItem("Hourmorrow/Build Windows playtest")]
        public static void Build()
        {
            var output = Path.GetFullPath("Builds/" + PlayerSettings.bundleVersion + "/Hourmorrow.exe");
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length < 2 || scenes[0] != Boot.Entry || !scenes.Contains(Boot.Porch))
                throw new InvalidOperationException("Boot must be first with MirrorPorch enabled.");
            if (File.Exists(output))
                throw new IOException("Keep the previous build. Move it or change the build version before rebuilding.");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                target = BuildTarget.StandaloneWindows64,
                scenes = scenes,
                locationPathName = output,
                options = BuildOptions.CompressWithLz4HC
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Build failed. See Unity console.");
            UnityEngine.Debug.Log($"Windows build {output} • {report.summary.totalSize} bytes, {report.summary.totalErrors} errors.");
        }
    }
}
