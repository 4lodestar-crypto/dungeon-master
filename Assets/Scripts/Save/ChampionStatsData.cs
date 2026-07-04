using System;
using System.Collections.Generic;

namespace DungeonMaster.Save
{
    /// <summary>
    /// Serializable data for a single champion's stats.
    /// </summary>
    [Serializable]
    public class ChampionStatsData
    {
        public string championName;
        public string championClass;
        public string race;
        public int level;
        public int currentHP;
        public int maxHP;
        public int currentMP;
        public int maxMP;
        public int experiencePoints;
        public int experienceToNextLevel;
        public int strength;
        public int dexterity;
        public int intelligence;
        public int wisdom;
        public int constitution;
        public int charisma;
        public int armorClass;
        public int attackBonus;
        public int saveBonus;
        public List<string> learnedSkills;
        public string portraitId;

        public ChampionStatsData()
        {
            learnedSkills = new List<string>();
        }

        public ChampionStatsData(
            string name,
            string championClass,
            string race,
            int level,
            int hp,
            int maxHp,
            int mp,
            int maxMp,
            int xp,
            int xpNext,
            int str,
            int dex,
            int intel,
            int wis,
            int con,
            int cha,
            int ac,
            int atk,
            int save)
        {
            championName = name;
            this.championClass = championClass;
            this.race = race;
            this.level = level;
            currentHP = hp;
            maxHP = maxHp;
            currentMP = mp;
            maxMP = maxMp;
            experiencePoints = xp;
            experienceToNextLevel = xpNext;
            strength = str;
            dexterity = dex;
            intelligence = intel;
            wisdom = wis;
            constitution = con;
            charisma = cha;
            armorClass = ac;
            attackBonus = atk;
            saveBonus = save;
            learnedSkills = new List<string>();
        }
    }
}
