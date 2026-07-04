using System;
using System.Collections.Generic;

namespace DungeonMaster.Save
{
    /// <summary>
    /// Top-level container for all savable game state.
    /// </summary>
    [Serializable]
    public class GameData
    {
        // ---- Metadata ----
        public int dataVersion;
        public string saveTimestamp;

        // ---- Champions ----
        public List<ChampionStatsData> champions;

        // ---- Inventory ----
        public InventoryData inventory;

        // ---- Dungeon State ----
        public int currentFloorNumber;
        public string currentFloorName;
        public List<DungeonFloorStateData> dungeonFloors;

        // ---- Spell Progress ----
        public SpellProgressData spellProgress;

        // ---- Game Progress ----
        public float totalPlayTimeSeconds;
        public int totalEnemiesDefeated;
        public int totalTreasuresFound;
        public int totalSecretsFound;
        public string currentQuestId;
        public List<string> completedQuestIds;
        public Dictionary<string, int> questProgress;
        public List<string> unlockedAchievements;

        // ---- Party Information ----
        public string partyName;
        public List<string> championNames;
        public string dungeonEntranceLevelName;

        public GameData()
        {
            dataVersion = 1;
            champions = new List<ChampionStatsData>();
            inventory = new InventoryData();
            dungeonFloors = new List<DungeonFloorStateData>();
            spellProgress = new SpellProgressData();
            completedQuestIds = new List<string>();
            questProgress = new Dictionary<string, int>();
            unlockedAchievements = new List<string>();
            championNames = new List<string>();
            currentFloorNumber = 1;
            totalPlayTimeSeconds = 0f;
            totalEnemiesDefeated = 0;
            totalTreasuresFound = 0;
            totalSecretsFound = 0;
            saveTimestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
        }
    }
}
