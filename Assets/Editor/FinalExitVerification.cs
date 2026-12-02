// AI-assisted verification utilities. Editor-only; never included in an APK.
// Results describe executed checks, not student or device acceptance.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Profiling;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Profiling;
using Unity.Profiling;

public static class FinalExitVerification
{
    public static string Arg(string name, string fallback)
    {
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, name);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : fallback;
    }

    public static string Output
    {
        get
        {
            string path = Path.GetFullPath(Arg("-finalExitOutput", ".utmp/week16"));
            Directory.CreateDirectory(path);
            return path;
        }
    }

    [Serializable] public class TextureRecord
    {
        public string path, format, graphicsFormat, filter, wrap, compression;
        public int width, height, defaultMaxSize, androidMaxSize;
        public long runtimeMemoryBytes;
        public bool androidOverride, mipmaps, readable;
    }

    [Serializable] public class Audit
    {
        public string unityVersion, activeBuildTarget, graphicsDevice, version, applicationId;
        public int androidVersionCode, minSdk, targetSdk, architecture;
        public string[] scenes;
        public List<TextureRecord> textures = new List<TextureRecord>();
    }

    public static void Inspect()
    {
        var audit = new Audit
        {
            unityVersion = Application.unityVersion,
            activeBuildTarget = EditorUserBuildSettings.activeBuildTarget.ToString(),
            graphicsDevice = SystemInfo.graphicsDeviceName + " / " + SystemInfo.graphicsDeviceType,
            version = PlayerSettings.bundleVersion,
            applicationId = PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android),
            androidVersionCode = PlayerSettings.Android.bundleVersionCode,
            minSdk = (int)PlayerSettings.Android.minSdkVersion,
            targetSdk = (int)PlayerSettings.Android.targetSdkVersion,
            architecture = (int)PlayerSettings.Android.targetArchitectures,
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray()
        };
        foreach (string path in new[] { "Assets/Welcome/2d-template.png", "Assets/Sprites/bg room.png" })
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var android = importer.GetPlatformTextureSettings("Android");
            audit.textures.Add(new TextureRecord
            {
                path = path, width = texture.width, height = texture.height,
                format = texture.format.ToString(), graphicsFormat = texture.graphicsFormat.ToString(),
                runtimeMemoryBytes = Profiler.GetRuntimeMemorySizeLong(texture),
                defaultMaxSize = importer.maxTextureSize, androidMaxSize = android.maxTextureSize,
                androidOverride = android.overridden, filter = importer.filterMode.ToString(),
                wrap = importer.wrapMode.ToString(), compression = importer.textureCompression.ToString(),
                mipmaps = importer.mipmapEnabled, readable = importer.isReadable
            });
        }
        File.WriteAllText(Path.Combine(Output, "Unity_Asset_Audit.json"), JsonUtility.ToJson(audit, true));
        MeasureDoorOverlap();
        string capture = Arg("-finalExitCapture", "");
        if (!string.IsNullOrEmpty(capture)) ExportCapture(capture);
        Debug.Log("FINAL_EXIT_AUDIT_COMPLETE " + Output);
    }

    public static void MeasureDoorOverlap()
    {
        var host = new GameObject("VerificationOnly", typeof(RectTransform));
        var door = new GameObject("VerificationDoor", typeof(RectTransform));
        try
        {
            var movement = host.AddComponent<PlayerMovement>();
            var a = host.GetComponent<RectTransform>();
            var b = door.GetComponent<RectTransform>();
            a.sizeDelta = b.sizeDelta = new Vector2(100, 100);
            var method = typeof(PlayerMovement).GetMethod("IsTouching", BindingFlags.Instance | BindingFlags.NonPublic);
            var check = (Func<RectTransform, RectTransform, bool>)Delegate.CreateDelegate(typeof(Func<RectTransform, RectTransform, bool>), movement, method);
            var results = new List<string> { "Test,Expected,Actual,Result" };
            b.position = Vector3.zero;
            AddCase(results, "Overlapping rectangles", true, check(a,b));
            b.position = new Vector3(200,0,0);
            AddCase(results, "Separated rectangles", false, check(a,b));
            b.position = new Vector3(100,0,0);
            AddCase(results, "Touching edges match Rect.Overlaps policy", false, check(a,b));
            b.position = new Vector3(99,0,0);
            AddCase(results, "One-unit overlap", true, check(a,b));
            b.position = new Vector3(0,200,0);
            AddCase(results, "Vertical separation", false, check(a,b));
            for (int i=0; i<100; i++) check(a,b);
            const int count = 10000;
            long allocations;
            using (var recorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "GC.Alloc", 1,
                ProfilerRecorderOptions.SumAllSamplesInFrame | ProfilerRecorderOptions.CollectOnlyOnCurrentThread))
            {
                if (!recorder.Valid) throw new Exception("GC.Alloc recorder unavailable");
                for (int i=0; i<count; i++) check(a,b);
                recorder.Stop();
                allocations = recorder.Count == 0 ? 0 : recorder.GetSample(0).Count;
            }
            long controlCount;
            using (var control = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "GC.Alloc", 1,
                ProfilerRecorderOptions.SumAllSamplesInFrame | ProfilerRecorderOptions.CollectOnlyOnCurrentThread))
            {
                GC.KeepAlive(new byte[256]);
                control.Stop();
                controlCount = control.Count == 0 ? 0 : control.GetSample(0).Count;
            }
            if (controlCount < 1) throw new Exception("GC.Alloc positive control failed; no valid measurement");
            File.WriteAllLines(Path.Combine(Output,"Door_Overlap_Regression.csv"), results);
            File.WriteAllText(Path.Combine(Output,"Door_Overlap_GC_Allocations.csv"),
                "Environment,Operation,Iterations,Allocation_count,Allocations_per_call,Positive_control_count,Scope\nUnity Editor Edit Mode,PlayerMovement.IsTouching," + count + "," + allocations + "," +
                ((double)allocations/count).ToString("R",CultureInfo.InvariantCulture) + "," + controlCount + ",Unity GC.Alloc recorder; warmed delegate; not whole-game FPS\n");
            if (results.Any(r=>r.EndsWith(",FAIL"))) throw new Exception("Door overlap regression failed");
        }
        finally { UnityEngine.Object.DestroyImmediate(host); UnityEngine.Object.DestroyImmediate(door); }
    }

    static void AddCase(List<string> rows, string name, bool expected, bool actual)
    { rows.Add(name + "," + expected + "," + actual + "," + (expected == actual ? "PASS" : "FAIL")); }

    static string Counter(RawFrameDataView view, string name)
    {
        int id = view.GetMarkerId(name);
        return id < 0 || !view.HasCounterValue(id) ? "" : view.GetCounterValueAsLong(id).ToString(CultureInfo.InvariantCulture);
    }

    public static void ExportCapture(string path)
    {
        ProfilerDriver.enabled = false;
        ProfilerDriver.ClearAllFrames();
        if (!ProfilerDriver.LoadProfile(Path.GetFullPath(path), false)) throw new Exception("Profiler capture could not be loaded");
        var rows = new StringBuilder("Frame_index,Main_thread_frame_ms,GPU_frame_ms,Total_used_memory_bytes,Texture_memory_bytes,GC_allocated_in_frame_bytes,SetPass_calls,Draw_calls,Triangles,Vertices\n");
        int count = 0;
        for (int frame=ProfilerDriver.firstFrameIndex; frame<=ProfilerDriver.lastFrameIndex; frame++)
        {
            using (var data = ProfilerDriver.GetRawFrameDataView(frame, 0))
            {
                if (!data.valid) continue;
                count++;
                rows.AppendLine(string.Join(",", new[] {
                    frame.ToString(), data.frameTimeMs.ToString("R",CultureInfo.InvariantCulture),
                    data.frameGpuTimeMs.ToString("R",CultureInfo.InvariantCulture),
                    Counter(data,"Total Used Memory"), Counter(data,"Texture Memory"),
                    Counter(data,"GC Allocated In Frame"), Counter(data,"SetPass Calls Count"),
                    Counter(data,"Draw Calls Count"), Counter(data,"Triangles Count"), Counter(data,"Vertices Count")
                }));
            }
        }
        File.WriteAllText(Path.Combine(Output,"Raw_Capture_Frames.csv"), rows.ToString());
        File.WriteAllText(Path.Combine(Output,"Raw_Capture_Import.txt"),
            "Capture: " + Path.GetFileName(path) + "\nDecoded frames: " + count + "\nUnity: " + Application.unityVersion +
            "\nMain-thread frame duration includes Editor overhead and waits. Reciprocal is not independently verified game FPS. Missing counters are blank, not zero.\n");
        if (count == 0) throw new Exception("Capture loaded but no frame data was available");
    }

    public static void BuildAndroid()
    {
        string apk = Arg("-finalExitApk", "");
        if (string.IsNullOrEmpty(apk)) throw new ArgumentException("-finalExitApk required");
        string full = Path.GetFullPath(apk);
        if (File.Exists(full)) throw new IOException("Refusing to overwrite existing APK: " + full);
        Directory.CreateDirectory(Path.GetDirectoryName(full));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
            target = BuildTarget.Android, locationPathName = full, options = BuildOptions.None
        });
        File.WriteAllText(Path.Combine(Output,"Build_Result.txt"),
            "Result: " + report.summary.result + "\nErrors: " + report.summary.totalErrors +
            "\nWarnings: " + report.summary.totalWarnings + "\nDuration: " + report.summary.totalTime +
            "\nBuild GUID: " + report.summary.guid + "\nAPK: " + full + "\nUnity: " + Application.unityVersion +
            "\nVersion: " + PlayerSettings.bundleVersion + "\nVersion code: " + PlayerSettings.Android.bundleVersionCode);
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("Android build failed");
    }
}
