using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace DungeonMaster.Save
{
    /// <summary>
    /// Singleton manager for the save/load system.
    /// Handles persistence to Application.persistentDataPath.
    /// Supports 3 save slots.
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        #region Constants

        public const int SaveSlotCount = 3;
        private const string SaveFilePrefix = "save_slot_";
        private const string MetaFilePrefix = "meta_slot_";
        private const string FileExtension = ".json";

        #endregion

        #region Singleton

        private static SaveManager _instance;
        private static readonly object Lock = new object();

        /// <summary>
        /// Global singleton instance. Creates a persistent GameObject if none exists.
        /// </summary>
        public static SaveManager Instance
        {
            get
            {
                lock (Lock)
                {
                    if (_instance == null)
                    {
                        _instance = FindFirstObjectByType<SaveManager>();
                        if (_instance == null)
                        {
                            GameObject go = new GameObject("[SaveManager]");
                            _instance = go.AddComponent<SaveManager>();
                            DontDestroyOnLoad(go);
                        }
                    }
                    return _instance;
                }
            }
        }

        #endregion

        #region Events

        /// <summary>
        /// Fired after a save completes successfully.
        /// </summary>
        public event Action<int> OnSaveComplete;

        /// <summary>
        /// Fired after a load completes successfully.
        /// </summary>
        public event Action<int, GameData> OnLoadComplete;

        /// <summary>
        /// Fired after a save slot is deleted.
        /// </summary>
        public event Action<int> OnDeleteComplete;

        /// <summary>
        /// Fired when an error occurs during save/load operations.
        /// </summary>
        public event Action<int, string> OnError;

        #endregion

        #region Properties

        /// <summary>
        /// The save directory path (Application.persistentDataPath/Saves/).
        /// </summary>
        public string SaveDirectory
        {
            get
            {
                string dir = Path.Combine(Application.persistentDataPath, "Saves");
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                return dir;
            }
        }

        /// <summary>
        /// Whether a save/load operation is currently in progress.
        /// </summary>
        public bool IsBusy { get; private set; }

        /// <summary>
        /// The most recently loaded GameData, or null if none loaded.
        /// </summary>
        public GameData CurrentSaveData { get; private set; }

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Debug.LogWarning("Duplicate SaveManager detected. Destroying.");
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            // Ensure save directory exists
            string dir = SaveDirectory;
            Debug.Log($"[SaveManager] Save directory: {dir}");
        }

        #endregion

        #region Public API

        /// <summary>
        /// Save the provided GameData to the specified slot index.
        /// </summary>
        /// <param name="slotIndex">Slot index (0-based, 0 to SaveSlotCount-1)</param>
        /// <param name="data">The game data to save</param>
        public void Save(int slotIndex, GameData data)
        {
            if (slotIndex < 0 || slotIndex >= SaveSlotCount)
            {
                var msg = $"Invalid slot index: {slotIndex}. Must be 0-{SaveSlotCount - 1}.";
                Debug.LogError($"[SaveManager] {msg}");
                OnError?.Invoke(slotIndex, msg);
                return;
            }

            if (data == null)
            {
                var msg = "GameData is null. Cannot save.";
                Debug.LogError($"[SaveManager] {msg}");
                OnError?.Invoke(slotIndex, msg);
                return;
            }

            try
            {
                IsBusy = true;

                // Update metadata timestamp
                data.saveTimestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");

                // Save the full game data
                string savePath = GetSaveFilePath(slotIndex);
                JsonSerializationUtility.SerializeToFile(data, savePath);

                // Save the metadata separately (for quick UI display)
                SaveMetadata(slotIndex, data);

                Debug.Log($"[SaveManager] Saved to slot {slotIndex} at: {savePath}");
                Debug.Log($"[SaveManager]   Save size: {new FileInfo(savePath).Length} bytes");

                CurrentSaveData = data;
                OnSaveComplete?.Invoke(slotIndex);
            }
            catch (Exception ex)
            {
                var msg = $"Failed to save to slot {slotIndex}: {ex.Message}\n{ex.StackTrace}";
                Debug.LogError($"[SaveManager] {msg}");
                OnError?.Invoke(slotIndex, msg);
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Load game data from the specified slot index.
        /// </summary>
        /// <param name="slotIndex">Slot index (0-based)</param>
        /// <returns>The loaded GameData, or null if the slot is empty or corrupted</returns>
        public GameData Load(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= SaveSlotCount)
            {
                var msg = $"Invalid slot index: {slotIndex}. Must be 0-{SaveSlotCount - 1}.";
                Debug.LogError($"[SaveManager] {msg}");
                OnError?.Invoke(slotIndex, msg);
                return null;
            }

            try
            {
                IsBusy = true;

                string savePath = GetSaveFilePath(slotIndex);

                if (!File.Exists(savePath))
                {
                    Debug.Log($"[SaveManager] No save data found in slot {slotIndex}.");
                    return null;
                }

                string json = File.ReadAllText(savePath);
                var data = JsonSerializationUtility.Deserialize<GameData>(json);

                if (data == null)
                {
                    var msg = $"Deserialized GameData is null for slot {slotIndex}.";
                    Debug.LogWarning($"[SaveManager] {msg}");
                    OnError?.Invoke(slotIndex, msg);
                    return null;
                }

                Debug.Log($"[SaveManager] Loaded from slot {slotIndex}: " +
                          $"Floor={data.currentFloorName ?? "Unknown"}, " +
                          $"Party={data.partyName ?? "Unnamed"}, " +
                          $"Champions={data.champions?.Count ?? 0}");

                CurrentSaveData = data;
                OnLoadComplete?.Invoke(slotIndex, data);
                return data;
            }
            catch (Exception ex)
            {
                var msg = $"Failed to load from slot {slotIndex}: {ex.Message}\n{ex.StackTrace}";
                Debug.LogError($"[SaveManager] {msg}");
                OnError?.Invoke(slotIndex, msg);
                return null;
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Delete save data from the specified slot.
        /// </summary>
        /// <param name="slotIndex">Slot index (0-based)</param>
        public void Delete(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= SaveSlotCount)
            {
                var msg = $"Invalid slot index: {slotIndex}. Must be 0-{SaveSlotCount - 1}.";
                Debug.LogError($"[SaveManager] {msg}");
                OnError?.Invoke(slotIndex, msg);
                return;
            }

            try
            {
                string savePath = GetSaveFilePath(slotIndex);
                string metaPath = GetMetaFilePath(slotIndex);

                bool deletedSave = false;
                bool deletedMeta = false;

                if (File.Exists(savePath))
                {
                    File.Delete(savePath);
                    deletedSave = true;
                }

                if (File.Exists(metaPath))
                {
                    File.Delete(metaPath);
                    deletedMeta = true;
                }

                if (deletedSave || deletedMeta)
                {
                    Debug.Log($"[SaveManager] Deleted slot {slotIndex} (save={deletedSave}, meta={deletedMeta})");
                }
                else
                {
                    Debug.Log($"[SaveManager] Slot {slotIndex} was already empty (nothing to delete).");
                }

                if (CurrentSaveData != null && slotIndex == GetSlotForCurrentSave())
                {
                    CurrentSaveData = null;
                }

                OnDeleteComplete?.Invoke(slotIndex);
            }
            catch (Exception ex)
            {
                var msg = $"Failed to delete slot {slotIndex}: {ex.Message}";
                Debug.LogError($"[SaveManager] {msg}");
                OnError?.Invoke(slotIndex, msg);
            }
        }

        /// <summary>
        /// Get metadata for all save slots. Returns array of SaveSlotCount entries.
        /// Safe to call from UI thread — no heavy loading of full game data.
        /// </summary>
        /// <returns>Array of SaveSlotMetadata, one per slot</returns>
        public SaveSlotMetadata[] GetSavesList()
        {
            var saves = new SaveSlotMetadata[SaveSlotCount];

            for (int i = 0; i < SaveSlotCount; i++)
            {
                saves[i] = GetSlotMetadata(i);
            }

            return saves;
        }

        /// <summary>
        /// Check if a specific save slot has data.
        /// </summary>
        public bool HasSaveInSlot(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= SaveSlotCount)
                return false;

            string savePath = GetSaveFilePath(slotIndex);
            return File.Exists(savePath);
        }

        #endregion

        #region Private Helpers

        /// <summary>
        /// Get the full file path for a save slot's game data.
        /// </summary>
        private string GetSaveFilePath(int slotIndex)
        {
            return Path.Combine(SaveDirectory, $"{SaveFilePrefix}{slotIndex}{FileExtension}");
        }

        /// <summary>
        /// Get the full file path for a save slot's metadata.
        /// </summary>
        private string GetMetaFilePath(int slotIndex)
        {
            return Path.Combine(SaveDirectory, $"{MetaFilePrefix}{slotIndex}{FileExtension}");
        }

        /// <summary>
        /// Save metadata file for quick UI display.
        /// </summary>
        private void SaveMetadata(int slotIndex, GameData data)
        {
            var metadata = SaveSlotMetadata.FromGameData(slotIndex, data);
            string metaPath = GetMetaFilePath(slotIndex);
            JsonSerializationUtility.SerializeToFile(metadata, metaPath);
        }

        /// <summary>
        /// Load metadata for a single slot from its metadata file (or generate from save data).
        /// </summary>
        private SaveSlotMetadata GetSlotMetadata(int slotIndex)
        {
            string metaPath = GetMetaFilePath(slotIndex);

            // Try loading from separate metadata file first (fast path)
            if (File.Exists(metaPath))
            {
                try
                {
                    return JsonSerializationUtility.DeserializeFromFile<SaveSlotMetadata>(metaPath);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[SaveManager] Failed to load metadata for slot {slotIndex}: {ex.Message}");
                }
            }

            // Fallback: load from full save data
            string savePath = GetSaveFilePath(slotIndex);
            if (File.Exists(savePath))
            {
                try
                {
                    var data = JsonSerializationUtility.DeserializeFromFile<GameData>(savePath);
                    if (data != null)
                    {
                        var metadata = SaveSlotMetadata.FromGameData(slotIndex, data);
                        // Write metadata for next time
                        SaveMetadata(slotIndex, data);
                        return metadata;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[SaveManager] Failed to load full save for slot {slotIndex} metadata: {ex.Message}");
                }
            }

            // No data in this slot
            return new SaveSlotMetadata(slotIndex);
        }

        /// <summary>
        /// Try to determine which slot the CurrentSaveData was loaded from.
        /// Returns -1 if unknown.
        /// </summary>
        private int GetSlotForCurrentSave()
        {
            if (CurrentSaveData == null)
                return -1;

            // Check each slot's file to see if it matches current data by timestamp
            for (int i = 0; i < SaveSlotCount; i++)
            {
                string savePath = GetSaveFilePath(i);
                if (File.Exists(savePath))
                {
                    try
                    {
                        string json = File.ReadAllText(savePath);
                        if (json.Contains(CurrentSaveData.saveTimestamp))
                            return i;
                    }
                    catch { /* skip */ }
                }
            }

            return -1;
        }

        #endregion
    }
}
