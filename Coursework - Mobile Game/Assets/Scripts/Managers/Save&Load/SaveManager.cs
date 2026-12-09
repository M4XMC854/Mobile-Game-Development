using System;
using Unity.Profiling;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }
    public static GameSaveData Data { get; private set; } = new GameSaveData();

    public static string LoadedFrom { get; private set; } = "none";

    public static long Revision { get; private set; }
    static long writtenRevision;
    public static bool Dirty => Revision != writtenRevision;

    public static string LastSaveReason { get; private set; } = "";
    public static double LastSaveMs { get; private set; }
    public static bool SavingBlocked => SaveFile.BlockedByNewerSave;
    public static event Action<GameSaveData, string> Saved;
    public static event Action<GameSaveData> Loaded;
    [SerializeField] string slot = SaveFile.DefaultSlot;
    [Tooltip("Hard route: write the JSON on a background thread for event saves. Pause and focus-loss saves are always synchronous. Measure the synchronous write (LastSaveMs) before turning this on.")]
    [SerializeField] bool writeInBackground;

    static readonly ProfilerMarker saveMarker = new ProfilerMarker("CMP5402.Save");
    bool backgroundWriteRunning;

    
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SaveFile.Init();
        Load();
    }

    public void Load()
    {
        Data = SaveFile.Read(out string from, slot);
        LoadedFrom = from;
        Revision++;
        writtenRevision = Revision;        // what is in memory matches disk (or there is nothing on disk yet)
        Debug.Log($"[SaveManager] loaded from {from}: {Data}");
        Loaded?.Invoke(Data);
    }

    public static void MarkDirty() => Revision++;
    public static void Change(Action<GameSaveData> edit) { edit(Data); Revision++; }

    public static bool SaveNow(string reason, bool force = false)
    {
        if (Instance == null) { Debug.LogWarning("[SaveManager] no instance in the scene"); return false; }
        if (!Dirty && !force) return false;
        if (SaveFile.BlockedByNewerSave) { Debug.LogWarning("[SaveManager] not saving: a newer build's save is on disk"); return false; }

        bool mustBeSync = reason.StartsWith("pause") || reason.StartsWith("focus") || reason.StartsWith("destroy");
        if (Instance.writeInBackground && !mustBeSync)
        {
            _ = Instance.SaveNowAsync(reason);
            return true;
        }
        return Instance.WriteSync(reason);
    }

    (string json, long revision, GameSaveData snapshot) Snapshot()
    {
        Data.saveCounter++;
        Data.saveId = Guid.NewGuid().ToString("N");
        Data.savedAtUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        Revision++;                                   // the stamp itself is a change
        string json = JsonUtility.ToJson(Data);
        return (json, Revision, JsonUtility.FromJson<GameSaveData>(json));
    }

    bool WriteSync(string reason)
    {
        using (saveMarker.Auto())
        {
            var t = System.Diagnostics.Stopwatch.StartNew();
            var (json, rev, snapshot) = Snapshot();
            bool ok = SaveFile.WriteJson(json, slot, rev);
            t.Stop();
            LastSaveMs = t.Elapsed.TotalMilliseconds;
            Finish(ok, rev, snapshot, reason);
            Debug.Log($"[SaveManager] save ({reason}) {(ok ? "ok" : "FAILED")} in {LastSaveMs:F2} ms: {snapshot}");
            return ok;
        }
    }

    void Finish(bool ok, long rev, GameSaveData snapshot, string reason)
    {
        if (!ok) return;
        if (rev > writtenRevision) writtenRevision = rev;   // edits made after this snapshot stay dirty
        LastSaveReason = reason;
        Saved?.Invoke(snapshot, reason);
    }

    public async Awaitable<bool> SaveNowAsync(string reason)
    {
        if (backgroundWriteRunning) return false;         // still dirty: the follow-up write below will catch it
        backgroundWriteRunning = true;
        var (json, rev, snapshot) = Snapshot();
        string s = slot;
        bool ok = false;
        var t = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            await Awaitable.BackgroundThreadAsync();
            ok = SaveFile.WriteJson(json, s, rev);        // no Unity API calls on this thread
        }
        finally
        {
            await Awaitable.MainThreadAsync();
            backgroundWriteRunning = false;
        }
        LastSaveMs = t.Elapsed.TotalMilliseconds;
        Finish(ok, rev, snapshot, reason);
        // Only a SUCCESSFUL write earns a follow-up (edits arrived while it ran). A failed write (disk full,
        // permissions) leaves the data dirty for the next natural trigger instead of retrying in a loop.
        if (ok && Dirty && !SaveFile.BlockedByNewerSave) _ = SaveNowAsync(reason + " (follow-up)");
        else if (!ok) Debug.LogWarning("[SaveManager] background write failed; will try again at the next save trigger");
        return ok;
    }

    public static void Replace(GameSaveData data, string reason, string source = "replace")
    {
        Data = data?.Clone() ?? new GameSaveData();
        LoadedFrom = source;
        Revision++;
        SaveNow(reason, force: true);
        Loaded?.Invoke(Data);
    }

    public static void NewGame()
    {
        long counter = Data != null ? Data.saveCounter : 0;
        SaveFile.Delete(Instance != null ? Instance.slot : SaveFile.DefaultSlot);
        Replace(new GameSaveData { saveCounter = counter }, "new game", "new");
    }

    public static void DiscardNewerSave()
    {
        SaveFile.DiscardNewerSave(Instance != null ? Instance.slot : SaveFile.DefaultSlot);
        Instance?.Load();
    }

    void OnApplicationPause(bool paused)
    {
        if (paused) SaveNow("pause");            // synchronous even if a background write is running: newest wins
    }

    void OnApplicationFocus(bool focus)
    {
        if (!focus) SaveNow("focus lost");
    }

    void OnApplicationQuit()
    {
        SaveNow("quit (desktop/editor only)");
    }

    void OnDestroy()
    {
        if (Instance == this && Dirty) SaveNow("destroy");
    }
}
