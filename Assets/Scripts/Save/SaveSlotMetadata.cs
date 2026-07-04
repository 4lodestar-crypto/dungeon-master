using System;

namespace DungeonMaster.Save
{
    /// <summary>
    /// Metadata for a single save slot. Stored separately from GameData
    /// so the UI can display save info without loading the full game state.
    /// </summary>
    [Serializable]
    public class SaveSlotMetadata
    {
        public int slotIndex;
        public string saveTimestamp;
        public string levelName;
        public string partyName;
        public string[] championNames;
        public int championCount;
        public int currentFloor;
        public float totalPlayTimeSeconds;
        public int dataVersion;
        public bool hasSaveData;

        public SaveSlotMetadata()
        {
            slotIndex = -1;
            saveTimestamp = string.Empty;
            levelName = string.Empty;
            partyName = string.Empty;
            championNames = Array.Empty<string>();
            championCount = 0;
            currentFloor = 1;
            totalPlayTimeSeconds = 0f;
            dataVersion = 1;
            hasSaveData = false;
        }

        public SaveSlotMetadata(int index)
        {
            slotIndex = index;
            saveTimestamp = string.Empty;
            levelName = string.Empty;
            partyName = string.Empty;
            championNames = Array.Empty<string>();
            championCount = 0;
            currentFloor = 1;
            totalPlayTimeSeconds = 0f;
            dataVersion = 1;
            hasSaveData = false;
        }

        /// <summary>
        /// Create metadata from a loaded GameData object.
        /// </summary>
        public static SaveSlotMetadata FromGameData(int slotIndex, GameData data)
        {
            var metadata = new SaveSlotMetadata(slotIndex)
            {
                saveTimestamp = data.saveTimestamp,
                levelName = data.currentFloorName,
                partyName = data.partyName,
                championCount = data.champions?.Count ?? 0,
                currentFloor = data.currentFloorNumber,
                totalPlayTimeSeconds = data.totalPlayTimeSeconds,
                dataVersion = data.dataVersion,
                hasSaveData = true
            };

            if (data.champions != null)
            {
                metadata.championNames = new string[data.champions.Count];
                for (int i = 0; i < data.champions.Count; i++)
                {
                    metadata.championNames[i] = data.champions[i].championName ?? "Unknown";
                }
            }

            return metadata;
        }

        /// <summary>
        /// Human-readable formatted timestamp.
        /// </summary>
        public string FormattedTimestamp
        {
            get
            {
                if (string.IsNullOrEmpty(saveTimestamp))
                    return "Never";

                if (DateTime.TryParse(saveTimestamp, out DateTime dt))
                    return dt.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");

                return saveTimestamp;
            }
        }

        /// <summary>
        /// Human-readable play time string.
        /// </summary>
        public string FormattedPlayTime
        {
            get
            {
                var timeSpan = TimeSpan.FromSeconds(totalPlayTimeSeconds);
                return $"{(int)timeSpan.TotalHours}h {timeSpan.Minutes}m {timeSpan.Seconds}s";
            }
        }
    }
}
