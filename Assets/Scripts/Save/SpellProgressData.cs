using System;
using System.Collections.Generic;

namespace DungeonMaster.Save
{
    /// <summary>
    /// Serializable state of a single spell's progress.
    /// </summary>
    [Serializable]
    public class SpellProgressEntry
    {
        public string spellId;
        public string spellName;
        public string school;        // Fire, Ice, Healing, Arcane, Necromancy, etc.
        public int level;
        public bool isLearned;
        public bool isMemorized;
        public int currentCooldown;
        public int maxCooldown;
        public int castCount;
        public int successCount;
        public float masteryProgress; // 0.0 to 1.0

        public SpellProgressEntry() { }

        public SpellProgressEntry(string id, string name, string schoolType, int spellLevel)
        {
            spellId = id;
            spellName = name;
            school = schoolType;
            level = spellLevel;
            isLearned = false;
            isMemorized = false;
            currentCooldown = 0;
            maxCooldown = 0;
            castCount = 0;
            successCount = 0;
            masteryProgress = 0f;
        }
    }

    /// <summary>
    /// Serializable container for all spell progress data.
    /// </summary>
    [Serializable]
    public class SpellProgressData
    {
        public List<SpellProgressEntry> spells;
        public int totalSpellsLearned;
        public int totalSpellsCast;
        public int highestSpellLevelReached;

        public SpellProgressData()
        {
            spells = new List<SpellProgressEntry>();
            totalSpellsLearned = 0;
            totalSpellsCast = 0;
            highestSpellLevelReached = 0;
        }

        public SpellProgressData(List<SpellProgressEntry> spellList)
        {
            spells = spellList ?? new List<SpellProgressEntry>();
            totalSpellsLearned = 0;
            totalSpellsCast = 0;
            highestSpellLevelReached = 0;

            foreach (var spell in spells)
            {
                if (spell.isLearned) totalSpellsLearned++;
                totalSpellsCast += spell.castCount;
                if (spell.level > highestSpellLevelReached)
                    highestSpellLevelReached = spell.level;
            }
        }
    }
}
