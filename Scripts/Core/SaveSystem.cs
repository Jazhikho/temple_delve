using Godot;
using System;
using System.IO;
using System.Text.Json;

/// <summary>
/// Static JSON save-file I/O. Atomic temp-then-replace writes.
/// Path resolution via <see cref="ProjectSettings.GlobalizePath"/> must run on the main thread;
/// background threads use only <see cref="WriteAtomic(string, string, string, string)"/> with
/// pre-resolved absolute paths and <see cref="System.IO"/> APIs.
/// </summary>
public static class SaveSystem
{
    public const string SaveDirectoryUser = "user://saves";

    public const string SaveFileSuffix = ".save.json";

    public const string MetaFileSuffix = ".meta.json";

    public const string TempFileSuffix = ".tmp";

    private static readonly JsonSerializerOptions SerializerOptions = CreateSerializerOptions();

    private static string _cachedAbsoluteDirectory;

    /// <summary>
    /// Virtual path to the save JSON for a slot (for Godot <see cref="Godot.FileAccess"/> on the main thread).
    /// </summary>
    /// <param name="slotId">Slot identifier such as auto_0 or slot_1.</param>
    /// <returns>user:// path to the save file.</returns>
    public static string GetSavePath(string slotId)
    {
        return SaveDirectoryUser + "/" + slotId + SaveFileSuffix;
    }

    /// <summary>
    /// Virtual path to the metadata JSON for a slot.
    /// </summary>
    /// <param name="slotId">Slot identifier.</param>
    /// <returns>user:// path to the meta file.</returns>
    public static string GetMetaPath(string slotId)
    {
        return SaveDirectoryUser + "/" + slotId + MetaFileSuffix;
    }

    /// <summary>
    /// Returns the globalized absolute path to the saves directory.
    /// Must be called from the main thread. Caches after first resolution.
    /// </summary>
    /// <returns>Absolute filesystem path to the saves folder.</returns>
    public static string GetAbsoluteSaveDirectory()
    {
        if (string.IsNullOrEmpty(_cachedAbsoluteDirectory))
        {
            _cachedAbsoluteDirectory = ProjectSettings.GlobalizePath(SaveDirectoryUser);
        }

        return _cachedAbsoluteDirectory;
    }

    /// <summary>
    /// Creates the saves directory on disk if it does not exist.
    /// Must be called from the main thread before any writes.
    /// </summary>
    public static void EnsureSaveDirectoryExists()
    {
        string absDir = GetAbsoluteSaveDirectory();
        if (!Directory.Exists(absDir))
        {
            Directory.CreateDirectory(absDir);
        }
    }

    /// <summary>
    /// Absolute path to the save JSON file for a slot.
    /// </summary>
    /// <param name="slotId">Slot identifier.</param>
    /// <returns>Combined absolute path.</returns>
    public static string GetAbsoluteSavePath(string slotId)
    {
        return Path.Combine(GetAbsoluteSaveDirectory(), slotId + SaveFileSuffix);
    }

    /// <summary>
    /// Absolute path to the metadata JSON file for a slot.
    /// </summary>
    /// <param name="slotId">Slot identifier.</param>
    /// <returns>Combined absolute path.</returns>
    public static string GetAbsoluteMetaPath(string slotId)
    {
        return Path.Combine(GetAbsoluteSaveDirectory(), slotId + MetaFileSuffix);
    }

    /// <summary>
    /// Returns true when a save file exists for the slot.
    /// </summary>
    /// <param name="slotId">Slot identifier.</param>
    /// <returns>True when the save file is present.</returns>
    public static bool SlotExists(string slotId)
    {
        return Godot.FileAccess.FileExists(GetSavePath(slotId));
    }

    /// <summary>
    /// Serializes <see cref="SaveData"/> to JSON strings on the calling thread (typically main).
    /// </summary>
    /// <param name="data">Root document to serialize.</param>
    /// <param name="saveJson">Receives full save JSON.</param>
    /// <param name="metaJson">Receives metadata JSON.</param>
    /// <returns>False when <paramref name="data"/> is invalid or serialization throws.</returns>
    public static bool SerializeToJson(SaveData data, out string saveJson, out string metaJson)
    {
        saveJson = null;
        metaJson = null;

        if (data == null)
        {
            GD.PrintErr("SaveSystem.SerializeToJson: data is null.");
            return false;
        }

        if (string.IsNullOrEmpty(data.SlotId))
        {
            GD.PrintErr("SaveSystem.SerializeToJson: SlotId is empty.");
            return false;
        }

        try
        {
            saveJson = JsonSerializer.Serialize(data, SerializerOptions);
            metaJson = JsonSerializer.Serialize(data.BuildMetadata(), SerializerOptions);
            return true;
        }
        catch (Exception ex)
        {
            GD.PrintErr("SaveSystem.SerializeToJson: Serialization failed — " + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// Writes pre-serialized JSON atomically using only <see cref="System.IO"/>.
    /// Safe to call from a worker thread when paths are pre-resolved on the main thread.
    /// </summary>
    /// <param name="absSavePath">Absolute path to the final .save.json file.</param>
    /// <param name="absMetaPath">Absolute path to the final .meta.json file.</param>
    /// <param name="saveJson">Full save document JSON.</param>
    /// <param name="metaJson">Metadata JSON.</param>
    /// <returns>True when both files were written successfully.</returns>
    public static bool WriteAtomic(
        string absSavePath,
        string absMetaPath,
        string saveJson,
        string metaJson)
    {
        string absSaveTemp = absSavePath + TempFileSuffix;
        string absMetaTemp = absMetaPath + TempFileSuffix;

        try
        {
            File.WriteAllText(absSaveTemp, saveJson);
            File.WriteAllText(absMetaTemp, metaJson);

            if (File.Exists(absSavePath))
            {
                File.Replace(absSaveTemp, absSavePath, null);
            }
            else
            {
                File.Move(absSaveTemp, absSavePath);
            }

            if (File.Exists(absMetaPath))
            {
                File.Replace(absMetaTemp, absMetaPath, null);
            }
            else
            {
                File.Move(absMetaTemp, absMetaPath);
            }

            return true;
        }
        catch (Exception ex)
        {
            GD.PrintErr(
                "SaveSystem.WriteAtomic: Failed for '"
                + absSavePath
                + "' — "
                + ex.Message);
            TryDeleteQuietly(absSaveTemp);
            TryDeleteQuietly(absMetaTemp);
            return false;
        }
    }

    /// <summary>
    /// Synchronously ensures the save folder exists, serializes, and writes both files on the calling thread.
    /// </summary>
    /// <param name="data">Root save document.</param>
    /// <returns>True when both files were written successfully.</returns>
    public static bool SaveSync(SaveData data)
    {
        if (data == null)
        {
            GD.PrintErr("SaveSystem.SaveSync: data is null.");
            return false;
        }

        if (string.IsNullOrEmpty(data.SlotId))
        {
            GD.PrintErr("SaveSystem.SaveSync: SaveData.SlotId is empty.");
            return false;
        }

        EnsureSaveDirectoryExists();

        if (!SerializeToJson(data, out string saveJson, out string metaJson))
        {
            return false;
        }

        string absSavePath = GetAbsoluteSavePath(data.SlotId);
        string absMetaPath = GetAbsoluteMetaPath(data.SlotId);

        return WriteAtomic(absSavePath, absMetaPath, saveJson, metaJson);
    }

    /// <summary>
    /// Reads and deserializes a save file. Does not validate schema version;
    /// callers must run <see cref="SaveData.TryValidateForLoad"/>.
    /// </summary>
    /// <param name="slotId">Slot identifier.</param>
    /// <returns>Deserialized data, or null on failure.</returns>
    public static SaveData Load(string slotId)
    {
        string savePath = GetSavePath(slotId);
        if (!Godot.FileAccess.FileExists(savePath))
        {
            GD.PrintErr("SaveSystem.Load: Slot '" + slotId + "' does not exist.");
            return null;
        }

        string json = Godot.FileAccess.GetFileAsString(savePath);
        if (string.IsNullOrEmpty(json))
        {
            GD.PrintErr("SaveSystem.Load: Slot '" + slotId + "' is empty.");
            return null;
        }

        try
        {
            SaveData data = JsonSerializer.Deserialize<SaveData>(json, SerializerOptions);
            if (data == null)
            {
                GD.PrintErr("SaveSystem.Load: Deserialization returned null for '" + slotId + "'.");
            }

            return data;
        }
        catch (Exception ex)
        {
            GD.PrintErr("SaveSystem.Load: Deserialization failed for '" + slotId + "' — " + ex.Message);
            return null;
        }
    }

    /// <summary>
    /// Reads metadata from the sidecar file without loading the full save.
    /// </summary>
    /// <param name="slotId">Slot identifier.</param>
    /// <returns>Metadata, or null when missing or corrupt.</returns>
    public static SaveMetadata LoadMetadata(string slotId)
    {
        string metaPath = GetMetaPath(slotId);
        if (!Godot.FileAccess.FileExists(metaPath))
        {
            return null;
        }

        string json = Godot.FileAccess.GetFileAsString(metaPath);
        if (string.IsNullOrEmpty(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<SaveMetadata>(json, SerializerOptions);
        }
        catch (Exception ex)
        {
            GD.PrintErr("SaveSystem.LoadMetadata: Failed for '" + slotId + "' — " + ex.Message);
            return null;
        }
    }

    /// <summary>
    /// Deletes save and metadata files for a slot using cached absolute paths.
    /// </summary>
    /// <param name="slotId">Slot identifier.</param>
    /// <returns>True when at least one file was removed.</returns>
    public static bool DeleteSlot(string slotId)
    {
        bool anyDeleted = false;
        string absSavePath = GetAbsoluteSavePath(slotId);
        string absMetaPath = GetAbsoluteMetaPath(slotId);

        try
        {
            if (File.Exists(absSavePath))
            {
                File.Delete(absSavePath);
                anyDeleted = true;
            }

            if (File.Exists(absMetaPath))
            {
                File.Delete(absMetaPath);
                anyDeleted = true;
            }
        }
        catch (Exception ex)
        {
            GD.PrintErr("SaveSystem.DeleteSlot: Failed for '" + slotId + "' — " + ex.Message);
            return false;
        }

        return anyDeleted;
    }

    private static void TryDeleteQuietly(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch
        {
            // best-effort cleanup
        }
    }

    private static JsonSerializerOptions CreateSerializerOptions()
    {
        JsonSerializerOptions options = new JsonSerializerOptions();
        options.WriteIndented = true;
        options.IncludeFields = false;
        options.PropertyNameCaseInsensitive = true;
        options.ReadCommentHandling = JsonCommentHandling.Disallow;
        options.AllowTrailingCommas = false;
        return options;
    }
}
