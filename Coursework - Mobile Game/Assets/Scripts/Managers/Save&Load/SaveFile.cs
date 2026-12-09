using System;
using System.IO;
using UnityEngine;


public static class SaveFile
{
    public const string DefaultSlot = "save";

    static string dir;
    static readonly object gate = new object();
    static long highestWrittenRevision = -1;

    public static void Init() { if (dir == null) dir = Application.persistentDataPath; }

    public static string Dir { get { Init(); return dir; } }
    public static string PathFor(string file) => Path.Combine(Dir, file);
    public static string MainPath(string slot = DefaultSlot) => PathFor(slot + ".json");
    public static string BackupPath(string slot = DefaultSlot) => PathFor(slot + ".bak");
    public static string UnsupportedPath(string slot = DefaultSlot) => PathFor(slot + ".newer.json");

    public static bool BlockedByNewerSave { get; private set; }

    public static bool Exists(string slot = DefaultSlot) => File.Exists(MainPath(slot)) || File.Exists(BackupPath(slot));

    public static bool Write(GameSaveData data, string slot = DefaultSlot) =>
        WriteJson(JsonUtility.ToJson(data), slot, long.MaxValue);

    public static bool WriteJson(string json, string slot, long revision)
    {
        if (BlockedByNewerSave)
        {
            Debug.LogWarning("[SaveFile] write refused: the save on disk is from a newer build (see DiscardNewerSave)");
            return false;
        }
        string final = MainPath(slot), backup = BackupPath(slot);
        string temp = PathFor(slot + "." + Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            Directory.CreateDirectory(Dir);
            File.WriteAllText(temp, json);                    // 1. write beside the real file
            lock (gate)                                       // 2. one swap at a time, newest revision wins
            {
                if (revision <= highestWrittenRevision && revision != long.MaxValue)
                {
                    File.Delete(temp);
                    return false;                             // an older snapshot finishing late: dropped
                }
                if (File.Exists(final))
                    File.Replace(temp, final, backup);        // swap in; the old file becomes .bak
                else
                    File.Move(temp, final);
                if (revision != long.MaxValue) highestWrittenRevision = revision;
            }
            return true;
        }
        catch (Exception e)                                   // IOException, UnauthorizedAccessException, disk full
        {
            Debug.LogError($"[SaveFile] write failed for {slot}: {e.Message}");
            try { if (File.Exists(temp)) File.Delete(temp); } catch (Exception) { }
            return false;
        }
    }


    public static GameSaveData Read(out string source, string slot = DefaultSlot)
    {
        BlockedByNewerSave = false;
        foreach (var (path, label) in new[] { (MainPath(slot), "main"), (BackupPath(slot), "backup") })
        {
            if (!File.Exists(path)) continue;
            try
            {
                var data = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(path));



                if (data == null) throw new InvalidDataException("empty JSON");
                if (data.version > GameSaveData.CurrentVersion)
                {
                    // Keep it. The player updated the game on another phone, or downgraded this one.
                    BlockedByNewerSave = true;
                    Debug.LogWarning($"[SaveFile] {label} file is version {data.version}; this build understands {GameSaveData.CurrentVersion}. Saving is disabled until the game is updated or the file is discarded.");
                    source = "blocked";
                    return new GameSaveData();
                }
                source = label;
                return Normalise(data);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveFile] {label} file unusable ({e.Message}); trying the next");
            }
        }
        source = "new";
        return new GameSaveData();
    }

    public static GameSaveData Read(string slot = DefaultSlot) => Read(out _, slot);


    public static GameSaveData Normalise(GameSaveData data)
    {
        if (data == null) throw new InvalidDataException("no data");
        if (data.version > GameSaveData.CurrentVersion)
            throw new InvalidDataException($"save version {data.version} is newer than this build ({GameSaveData.CurrentVersion})");
        Migrate(data);
        // Valid JSON can still carry impossible values or missing collections. Repair rather than crash later.
        data.saveId ??= "";
        data.saveCounter = Math.Max(0, data.saveCounter);
        data.savedAtUnixSeconds = Math.Max(0, data.savedAtUnixSeconds);
        return data;
    }


    static void Migrate(GameSaveData data)
    {
        if (data.version < 1)
        {
            data.version = GameSaveData.CurrentVersion;
        }

    }


    public static void DiscardNewerSave(string slot = DefaultSlot)
    {
        try
        {
            if (File.Exists(MainPath(slot))) File.Copy(MainPath(slot), UnsupportedPath(slot), overwrite: true);
            Delete(slot);
        }
        catch (Exception e) { Debug.LogWarning("[SaveFile] could not set the newer save aside: " + e.Message); }
        BlockedByNewerSave = false;
    }

    public static void Delete(string slot = DefaultSlot)
    {
        foreach (var p in new[] { MainPath(slot), BackupPath(slot) })
            try { if (File.Exists(p)) File.Delete(p); } catch (Exception e) { Debug.LogWarning($"[SaveFile] could not delete {p}: {e.Message}"); }
        lock (gate) highestWrittenRevision = -1;
    }

    // ---- test helpers (used by SaveTestMenu and the lab's test matrix) ----


    public static void CorruptForTesting(string slot = DefaultSlot)
    {
        string p = MainPath(slot);
        if (!File.Exists(p)) return;
        string text = File.ReadAllText(p);
        File.WriteAllText(p, text.Substring(0, text.Length / 2));
    }


    public static void SetFutureVersionForTesting(string slot = DefaultSlot)
    {
        var data = Read(slot);
        data.version = 99;
        File.WriteAllText(MainPath(slot), JsonUtility.ToJson(data));
    }
}
