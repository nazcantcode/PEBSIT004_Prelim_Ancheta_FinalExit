// AI-assisted, Editor-only functional verification and profiling.
// Test-generated PlayerPrefs are restored when the run ends.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using TMPro;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.EditorCoroutines.Editor;

[InitializeOnLoad]
public static class FinalExitPlayVerification
{
    const string Key = "FinalExit.VerificationRunning";
    static bool probeStarted;
    static FinalExitPlayVerification()
    {
        EditorApplication.delayCall += TryStartProbe;
        EditorApplication.playModeStateChanged += state => {
            if (!SessionState.GetBool(Key, false)) return;
            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                EditorApplication.delayCall += TryStartProbe;
            }
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                SessionState.SetBool(Key,false);
                EditorApplication.delayCall += () => EditorApplication.Exit(SessionState.GetInt("FinalExit.VerificationExit",1));
            }
        };
    }
    static void TryStartProbe()
    {
        if(probeStarted || !EditorApplication.isPlaying || !SessionState.GetBool(Key,false))return;
        probeStarted=true;
        Debug.Log("FINAL_EXIT_PLAY_PROBE_START");
        new FinalExitPlayProbe().Begin();
    }
    public static void Begin()
    {
        if (Application.isBatchMode) throw new Exception("Use a normal Editor with graphics for screenshot and profile capture.");
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenuScene.unity");
        SetGameView();
        SessionState.SetBool(Key,true);
        EditorApplication.EnterPlaymode();
    }
    static void SetGameView()
    {
        var assembly = typeof(Editor).Assembly;
        var viewType = assembly.GetType("UnityEditor.GameView");
        var view = EditorWindow.GetWindow(viewType);
        var sizesType = assembly.GetType("UnityEditor.GameViewSizes");
        var singletonType = typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
        var sizes = singletonType.GetProperty("instance").GetValue(null);
        var groupEnum = assembly.GetType("UnityEditor.GameViewSizeGroupType");
        var group = sizesType.GetMethod("GetGroup").Invoke(sizes,new[]{Enum.Parse(groupEnum,"Android")});
        var type = assembly.GetType("UnityEditor.GameViewSize");
        var sizeEnum = assembly.GetType("UnityEditor.GameViewSizeType");
        var entry = Activator.CreateInstance(type,new[]{Enum.Parse(sizeEnum,"FixedResolution"),(object)2400,1080,"FINAL EXIT Verification 2400x1080"});
        group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{entry});
        int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);
        viewType.GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).SetValue(view,count-1);
        view.Show(); view.Focus();
    }
}

public class FinalExitPlayProbe
{
    string output;
    readonly List<string> tests = new List<string>{"Test_ID,Case,Result,Actual,Environment"};
    readonly List<string> errors = new List<string>();
    readonly string[] keys = {"FE_PlayerName","FE_BestScore","FE_HighestRoom"};
    bool[] existed;
    string oldName;
    int oldScore, oldRoom;
    int testId;
    int oldTarget;
    bool oldBackground;
    public void Begin() => EditorCoroutineUtility.StartCoroutineOwnerless(Run());
    IEnumerator Run()
    {
        output = FinalExitVerification.Output;
        string backupPath=Path.Combine(output,"Profile_Backup.json");
        if(File.Exists(backupPath))
        {
            var backup=JsonUtility.FromJson<ProfileBackup>(File.ReadAllText(backupPath));
            existed=backup.existed;oldName=backup.name;oldScore=backup.score;oldRoom=backup.room;
            RestoreProfile();
            var loadedProfile=Find<PlayerProfileManager>();if(loadedProfile!=null)loadedProfile.LoadProfile();
        }
        existed = keys.Select(PlayerPrefs.HasKey).ToArray();
        oldName = PlayerPrefs.GetString(keys[0]); oldScore=PlayerPrefs.GetInt(keys[1]); oldRoom=PlayerPrefs.GetInt(keys[2]);
        File.WriteAllText(Path.Combine(output,"Profile_Backup.json"), JsonUtility.ToJson(new ProfileBackup{existed=existed,name=oldName,score=oldScore,room=oldRoom},true));
        oldTarget=Application.targetFrameRate; oldBackground=Application.runInBackground;
        Application.runInBackground=true; Application.targetFrameRate=60;
        Application.logMessageReceived += OnLog;
        var routine = Verify();
        bool passed=true;
        while (true)
        {
            bool next=false; object current=null;
            try { next=routine.MoveNext(); if(next) current=routine.Current; }
            catch(Exception ex) { errors.Add(ex.ToString()); passed=false; }
            if(!next || !passed) break;
            yield return current;
        }
        UnityEngine.Profiling.Profiler.enabled=false;
        UnityEngine.Profiling.Profiler.enableBinaryLog=false;
        ProfilerDriver.enabled=false;
        RestoreProfile();
        Application.targetFrameRate=oldTarget; Application.runInBackground=oldBackground;
        Application.logMessageReceived-=OnLog;
        tests.Add("ENV-DEVICE,Physical Android installation and touch testing,NOT RUN,Separate adb verification required,Unity Editor");
        tests.Add("ENV-CONSOLE,Runtime errors and exceptions,"+(errors.Count==0?"PASS":"FAIL")+","+errors.Count+" recorded,Unity Editor");
        File.WriteAllLines(Path.Combine(output,"PlayMode_Regression.csv"),tests);
        File.WriteAllLines(Path.Combine(output,"PlayMode_Errors.txt"), errors.Count==0?new[]{"No runtime errors or exceptions observed during this automated run."}:errors);
        File.WriteAllText(Path.Combine(output,"PlayMode_Complete.txt"), passed && errors.Count==0 ? "PASS" : "FAIL");
        SessionState.SetInt("FinalExit.VerificationExit",passed && errors.Count==0 ? 0 : 1);
        EditorApplication.Exit(passed && errors.Count==0 ? 0 : 1);
    }
    [Serializable] class ProfileBackup {public bool[] existed;public string name;public int score,room;}
    void RestoreProfile()
    {
        if(existed==null)return;
        if(existed[0])PlayerPrefs.SetString(keys[0],oldName);else PlayerPrefs.DeleteKey(keys[0]);
        if(existed[1])PlayerPrefs.SetInt(keys[1],oldScore);else PlayerPrefs.DeleteKey(keys[1]);
        if(existed[2])PlayerPrefs.SetInt(keys[2],oldRoom);else PlayerPrefs.DeleteKey(keys[2]);
        PlayerPrefs.Save();
    }
    void OnLog(string message,string stack,LogType type) {if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors.Add(message+"\n"+stack);}
    void Check(string name,bool result,string actual)
    {
        tests.Add("W"+FinalExitVerification.Arg("-finalExitWeek","16")+"-"+(++testId).ToString("00")+",\""+name+"\","+(result?"PASS":"FAIL")+",\""+actual.Replace("\"","'")+"\",Unity Editor automated Play Mode");
        File.WriteAllLines(Path.Combine(output,"PlayMode_Progress.csv"),tests);
        if(!result)throw new Exception("Verification failed: "+name+"; "+actual);
    }
    T Find<T>() where T:UnityEngine.Object => UnityEngine.Object.FindAnyObjectByType<T>();
    static T Field<T>(object instance,string name) => (T)instance.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(instance);
    static void SetField(object instance,string name,object value) => instance.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(instance,value);
    void Click(string name) => UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Include).First(b=>b.name==name&&b.gameObject.activeInHierarchy).onClick.Invoke();
    void Pointer(string name,bool down)
    {
        var b=GameObject.Find(name);
        var data=new PointerEventData(EventSystem.current);
        if(down)ExecuteEvents.Execute(b,data,ExecuteEvents.pointerDownHandler);else ExecuteEvents.Execute(b,data,ExecuteEvents.pointerUpHandler);
    }
    void Capture(string name) => ScreenCapture.CaptureScreenshot(Path.Combine(output,name+".png"));
    void Choose(GameManager gm,int door)
    {
        var movement=gm.playerMovement;
        var target=door==1?movement.doorA:door==2?movement.doorB:movement.doorC;
        movement.GetComponent<RectTransform>().position=target.position;
        typeof(PlayerMovement).GetMethod("CheckDoorSelection",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(movement,null);
        Click("ChooseButton");
    }
    IEnumerator Verify()
    {
        // A startup assembly reload can clear static fields without re-running Awake.
        // Start from a fresh scene and singleton, just as a fresh player launch does.
        foreach(var stale in UnityEngine.Object.FindObjectsByType<PlayerProfileManager>(FindObjectsInactive.Include))
            UnityEngine.Object.Destroy(stale.gameObject);
        PlayerProfileManager.Instance=null;
        yield return new EditorWaitForSeconds(0.2f);
        SceneManager.LoadScene("MainMenuScene");
        yield return new EditorWaitForSeconds(0.5f);
        var profile=Find<PlayerProfileManager>(); var menu=Find<MainMenuManager>();
        Check("Profile manager initialized",profile!=null,"Persistent manager exists");
        menu.ResetPlayerProfile();
        var form=Find<PlayerProfileUI>(); form.playerNameInput.text=""; Click("SaveProfileButton");
        Check("Empty name rejected",string.IsNullOrEmpty(profile.PlayerName)&&form.profileMessageText.text.Contains("2-20"),form.profileMessageText.text);
        form.playerNameInput.text="Verifier16"; Click("SaveProfileButton");
        Check("Profile creation and Main Menu",profile.PlayerName=="Verifier16"&&menu.mainMenuPanel.activeSelf,"Verifier16 saved; menu visible");
        Capture("Editor_Main_Menu"); yield return new EditorWaitForSeconds(0.12f);
        Click("HowToPlayButton"); Check("How to Play opens",menu.howToPlayPanel.activeSelf,"Instructions panel active");
        Capture("Editor_How_To_Play"); yield return new EditorWaitForSeconds(0.12f); Click("BackButton");
        if(FinalExitVerification.Arg("-finalExitWeek","16")!="16")
        {
            Click("CreditsButton");Check("Credits open",menu.CreditsPanel.activeSelf,"Credits visible");
            Capture("Editor_Credits");yield return new EditorWaitForSeconds(0.12f);
            Click("CreditsBackButton");Check("Credits return",menu.mainMenuPanel.activeSelf&&!menu.CreditsPanel.activeSelf,"Returned to Main Menu");
        }
        var loadRows=new List<string>{"Attempt,Elapsed_seconds,Procedure,Environment"};
        for(int i=1;i<=3;i++)
        {
            double start=Time.realtimeSinceStartupAsDouble; Click("PlayButton"); yield return null; yield return new EditorWaitForSeconds(0.12f);
            var loaded=Find<GameManager>(); Check("Start Game attempt "+i,loaded!=null&&Field<bool>(loaded,"canAnswer"),"Room 1 accepts input");
            loadRows.Add(i+","+(Time.realtimeSinceStartupAsDouble-start).ToString("R",CultureInfo.InvariantCulture)+",PlayButton callback to initialized Room 1 after rendered frame,Unity Editor automated");
            if(i<3){loaded.GoToMainMenu();yield return new EditorWaitForSeconds(0.35f);}
        }
        File.WriteAllLines(Path.Combine(output,"Optimized_Loading_Times.csv"),loadRows);
        var gm=Find<GameManager>(); var player=gm.playerMovement.GetComponent<RectTransform>();
        Check("Initial HUD",Field<int>(gm,"lives")==3&&Field<int>(gm,"score")==0,"3 lives; zero score");
        Capture("Editor_Gameplay"); yield return new EditorWaitForSeconds(0.12f);
        Vector2 before=player.anchoredPosition; Pointer("RightButton",true); yield return new EditorWaitForSeconds(0.25f); Pointer("RightButton",false);
        Check("Mobile pointer movement",player.anchoredPosition.x>before.x,"RightButton pointer-down moves player");
        player.anchoredPosition=new Vector2(gm.playerMovement.maxX,0);Pointer("RightButton",true);yield return new EditorWaitForSeconds(0.1f);Pointer("RightButton",false);
        Check("Movement boundary",player.anchoredPosition.x<=gm.playerMovement.maxX,"Right boundary clamped");
        gm.playerMovement.ResetPosition(); Click("PauseButton"); float timer=Field<float>(gm,"timeLeft");
        yield return new EditorWaitForSeconds(0.25f);
        Check("Pause freezes timer",Time.timeScale==0&&Field<float>(gm,"timeLeft")==timer,"Timer unchanged while paused");
        Capture("Editor_Pause"); yield return new EditorWaitForSeconds(0.12f); Click("ResumeButton");
        Check("Resume",Time.timeScale==1&&!gm.pausePanel.activeSelf,"Timer scale restored");
        Choose(gm,1);Check("Wrong answer loses one life",Field<int>(gm,"lives")==2,"Lives = "+Field<int>(gm,"lives"));
        SetField(gm,"timeLeft",15f); Choose(gm,2);
        Check("15-second scoring boundary",Field<int>(gm,"score")==100,"At exactly 15 seconds: +100");
        Choose(gm,2);Check("Repeated answer guarded",Field<int>(gm,"score")==100,"Transition cannot award twice");
        yield return new EditorWaitForSeconds(2.2f);
        Check("Room 2 memory phase",Field<int>(gm,"currentRoom")==2&&Field<bool>(gm,"memoryPhase"),"Room 2 memorization active");
        gm.PauseGame();Check("Memory phase pause restriction",Time.timeScale==1,"Pause intentionally unavailable during challenge");
        yield return new EditorWaitForSeconds(3.2f);Choose(gm,2);yield return new EditorWaitForSeconds(6.3f);
        Check("Room 3 observation",Field<int>(gm,"currentRoom")==3&&!Field<bool>(gm,"memoryPhase"),"Observation completed; answers available");
        Choose(gm,1);yield return new EditorWaitForSeconds(2.2f);Check("Room 4 progression",Field<int>(gm,"currentRoom")==4,"Room 4 reached");
        Choose(gm,2);yield return new EditorWaitForSeconds(2.2f);Check("Final code choices",gm.doorAText.text.Contains("3489"),"Correct collected code appears in room 5");
        Choose(gm,1);yield return new EditorWaitForSeconds(2.2f);
        Check("Game Clear and final bonus",gm.gameClearPanel.activeSelf&&Field<int>(gm,"score")==1200,"100 + 200 + 200 + 200 + 500 = "+Field<int>(gm,"score"));
        Capture("Editor_Game_Clear");yield return new EditorWaitForSeconds(0.12f);
        gm.GoToMainMenu();yield return new EditorWaitForSeconds(0.35f);menu=Find<MainMenuManager>();profile=Find<PlayerProfileManager>();profile.LoadProfile();
        Check("Saved progress",profile.BestScore==1200&&profile.HighestRoom==5,"Best 1200 and highest room 5 persist after scene navigation");
        Click("PlayButton");yield return new EditorWaitForSeconds(0.35f);gm=Find<GameManager>();
        SetField(gm,"timeLeft",0.01f);yield return new EditorWaitForSeconds(0.15f);
        Check("Timer expiration",Field<int>(gm,"lives")==2,"Timeout removes one life");
        Choose(gm,1);Choose(gm,1);yield return new EditorWaitForSeconds(1f);
        Check("Game Over",gm.gameOverPanel.activeSelf,"Game Over after lives exhausted");
        Capture("Editor_Game_Over");yield return new EditorWaitForSeconds(0.12f);Click("RetryButton");yield return new EditorWaitForSeconds(0.35f);
        gm=Find<GameManager>();Check("Retry resets run",Field<int>(gm,"lives")==3&&Field<int>(gm,"score")==0,"Room 1; 3 lives; score zero");
        // Fresh 65-second gameplay profile: move in a repeating square, no answers.
        if(FinalExitVerification.Arg("-finalExitWeek","16")=="16")
        {
        yield return new EditorWaitForSeconds(2f);
        var samples=new FrameSample[20000];int frames=0;int lastFrame=-1;
        using(var cpu=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread",1))
        using(var memory=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"Total Used Memory",1))
        using(var texture=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"Texture Memory",1))
        using(var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame",1))
        {
            ProfilerDriver.ClearAllFrames();ProfilerDriver.deepProfiling=false;ProfilerDriver.profileEditor=false;
            UnityEngine.Profiling.Profiler.logFile=Path.Combine(output,"Optimized_Full_Session.raw");
            UnityEngine.Profiling.Profiler.enableBinaryLog=true;ProfilerDriver.enabled=true;
            double start=Time.realtimeSinceStartupAsDouble;
            while(Time.realtimeSinceStartupAsDouble-start<65)
            {
                int step=(int)((Time.realtimeSinceStartupAsDouble-start)/4)%4;
                if(step==0)gm.playerMovement.PressRight();else if(step==1)gm.playerMovement.PressUp();else if(step==2)gm.playerMovement.PressLeft();else gm.playerMovement.PressDown();
                yield return null;
                if(frames<samples.Length && Time.frameCount!=lastFrame){lastFrame=Time.frameCount;samples[frames++]=new FrameSample{elapsed=Time.realtimeSinceStartupAsDouble-start,delta=Time.unscaledDeltaTime,cpu=cpu.Valid?cpu.LastValue:-1,memory=memory.Valid?memory.LastValue:-1,texture=texture.Valid?texture.LastValue:-1,gc=gc.Valid?gc.LastValue:-1,setPass=UnityStats.setPassCalls,draw=UnityStats.drawCalls,triangles=UnityStats.triangles,vertices=UnityStats.vertices};}
            }
            gm.playerMovement.ReleaseDirection();ProfilerDriver.enabled=false;UnityEngine.Profiling.Profiler.enableBinaryLog=false;
            ProfilerDriver.SaveProfile(Path.Combine(output,"Optimized_Retained_Frames.data"));
            var csv=new StringBuilder("Elapsed_seconds,Update_delta_seconds,Main_thread_nanoseconds,Total_used_memory_bytes,Texture_memory_bytes,GC_allocated_bytes,SetPass_calls,Draw_calls,Triangles,Vertices\n");
            for(int i=0;i<frames;i++){var s=samples[i];csv.AppendLine(string.Join(",",new[]{s.elapsed.ToString("R",CultureInfo.InvariantCulture),s.delta.ToString("R",CultureInfo.InvariantCulture),s.cpu.ToString(),s.memory.ToString(),s.texture.ToString(),s.gc.ToString(),s.setPass.ToString(),s.draw.ToString(),s.triangles.ToString(),s.vertices.ToString()}));}
            File.WriteAllText(Path.Combine(output,"Optimized_Session_Frames.csv"),csv.ToString());
            File.WriteAllText(Path.Combine(output,"Profile_Conditions.txt"),"Unity Editor Play Mode; Android target; Direct3D11; resolution "+Screen.width+"x"+Screen.height+"; quality "+QualitySettings.names[QualitySettings.GetQualityLevel()]+"; target 60; vSync "+QualitySettings.vSyncCount+"; Deep Profile disabled; duration "+samples[frames-1].elapsed+" seconds; "+frames+" Update samples.\nScenario: fresh room 1; 2-second warm-up; right/up/left/down input changes every 4 seconds for 65 seconds; no answer submission; natural timeouts. Instrumented Editor data, not Android runtime. Original student's exact input sequence was unavailable; full-session values are not a controlled comparison against that older capture. -1 means unavailable counter.\nRaw binary log preserves the session; .data contains the Profiler's retained frame window.\n");
        }
        Check("Sustained profiling",frames>0&&samples[frames-1].elapsed>=60,"At least 60 seconds of real-time Editor gameplay captured; nominal duration 65 seconds");
        Capture("Editor_After_Profile");yield return new EditorWaitForSeconds(0.12f);
        }
        gm.GoToMainMenu();yield return new EditorWaitForSeconds(0.35f);menu=Find<MainMenuManager>();menu.ResetPlayerProfile();
        profile=Find<PlayerProfileManager>();Check("Profile reset",string.IsNullOrEmpty(profile.PlayerName)&&profile.BestScore==0&&profile.HighestRoom==0,"Only the game's three profile keys reset; original test-machine profile restored afterward");
    }
    struct FrameSample {public double elapsed;public float delta;public long cpu,memory,texture,gc;public int setPass,draw,triangles,vertices;}
}
