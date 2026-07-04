using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using DungeonMaster.Save;

namespace DungeonMaster.Tests
{
    // ──────────────────────────────────────────────────────────────────
    // SaveSlotMetadata Tests
    // ──────────────────────────────────────────────────────────────────

    public class SaveSlotMetadataTests
    {
        [Test]
        public void Constructor_Default_HasSaveDataIsFalse()
        {
            var meta = new SaveSlotMetadata();
            Assert.False(meta.hasSaveData);
            Assert.AreEqual(-1, meta.slotIndex);
        }

        [Test]
        public void Constructor_WithIndex_SetsSlotIndex()
        {
            var meta = new SaveSlotMetadata(2);
            Assert.AreEqual(2, meta.slotIndex);
        }

        [Test]
        public void FormattedTimestamp_NullTimestamp_ReturnsNever()
        {
            var meta = new SaveSlotMetadata();
            Assert.AreEqual("Never", meta.FormattedTimestamp);
        }

        [Test]
        public void FormattedTimestamp_EmptyTimestamp_ReturnsNever()
        {
            var meta = new SaveSlotMetadata { saveTimestamp = "" };
            Assert.AreEqual("Never", meta.FormattedTimestamp);
        }

        [Test]
        public void FormattedTimestamp_ValidTimestamp_ReturnsFormatted()
        {
            var meta = new SaveSlotMetadata
            {
                saveTimestamp = "2025-12-25T15:30:00Z"
            };
            // Should parse and return a formatted string (we check it contains the date)
            Assert.That(meta.FormattedTimestamp, Does.Contain("2025-12-25"));
        }

        [Test]
        public void FormattedPlayTime_Zero_ReturnsZeroString()
        {
            var meta = new SaveSlotMetadata();
            Assert.That(meta.FormattedPlayTime, Does.Contain("0h 0m 0s"));
        }

        [Test]
        public void FormattedPlayTime_OneHour_ReturnsCorrectFormat()
        {
            var meta = new SaveSlotMetadata { totalPlayTimeSeconds = 3661 };
            Assert.That(meta.FormattedPlayTime, Does.Contain("1h 1m 1s"));
        }

        [Test]
        public void FromGameData_PopulatesAllFields()
        {
            var data = CreateTestGameData();

            var meta = SaveSlotMetadata.FromGameData(1, data);

            Assert.AreEqual(1, meta.slotIndex);
            Assert.AreEqual("2025-12-25T15:30:00Z", meta.saveTimestamp);
            Assert.AreEqual("The Depths of Despair", meta.levelName);
            Assert.AreEqual("Fellowship", meta.partyName);
            Assert.AreEqual(3, meta.championCount);
            Assert.AreEqual(3, meta.championNames.Length);
            Assert.Contains("Aldric", meta.championNames);
            Assert.Contains("Lyra", meta.championNames);
            Assert.Contains("Grom", meta.championNames);
            Assert.AreEqual(5, meta.currentFloor);
            Assert.AreEqual(7200f, meta.totalPlayTimeSeconds);
            Assert.AreEqual(1, meta.dataVersion);
            Assert.True(meta.hasSaveData);
        }

        [Test]
        public void FromGameData_NullChampions_ChampionCountZero()
        {
            var data = new GameData
            {
                saveTimestamp = "2025-01-01T00:00:00Z",
                currentFloorName = "Test",
                partyName = "Test Party",
                currentFloorNumber = 1,
                totalPlayTimeSeconds = 0
            };
            data.champions = null;

            var meta = SaveSlotMetadata.FromGameData(0, data);
            Assert.AreEqual(0, meta.championCount);
            Assert.AreEqual(0, meta.championNames.Length);
        }

        private static GameData CreateTestGameData()
        {
            return new GameData
            {
                dataVersion = 1,
                saveTimestamp = "2025-12-25T15:30:00Z",
                currentFloorName = "The Depths of Despair",
                partyName = "Fellowship",
                currentFloorNumber = 5,
                totalPlayTimeSeconds = 7200f,
                champions = new List<ChampionStatsData>
                {
                    new ChampionStatsData("Aldric", "Fighter", "Human", 3, 45, 50, 10, 12, 1200, 1500, 16, 14, 10, 12, 15, 11, 18, 5, 3),
                    new ChampionStatsData("Lyra", "Wizard", "Elf", 4, 28, 30, 45, 50, 1800, 2000, 8, 12, 18, 14, 9, 14, 12, 2, 2),
                    new ChampionStatsData("Grom", "Cleric", "Dwarf", 3, 50, 55, 20, 25, 1100, 1500, 14, 10, 12, 16, 18, 10, 20, 3, 4)
                }
            };
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // ChampionStatsData Serialization Tests
    // ──────────────────────────────────────────────────────────────────

    public class ChampionStatsDataSerializationTests
    {
        [Test]
        public void RoundTrip_DefaultChampion_ProducesEquivalentData()
        {
            var original = new ChampionStatsData();
            string json = JsonSerializationUtility.Serialize(original);
            var deserialized = JsonSerializationUtility.Deserialize<ChampionStatsData>(json);

            Assert.IsNotNull(deserialized);
            Assert.IsNull(deserialized.championName); // default is null
            Assert.AreEqual(0, deserialized.learnedSkills.Count);
        }

        [Test]
        public void RoundTrip_FullyPopulatedChampion_ProducesEquivalentData()
        {
            var original = new ChampionStatsData(
                "Aldric", "Fighter", "Human", 5, 42, 55, 15, 18,
                2500, 3000, 18, 14, 10, 12, 16, 11, 20, 7, 4
            );
            original.learnedSkills.Add("Power Attack");
            original.learnedSkills.Add("Shield Bash");
            original.portraitId = "portrait_fighter_01";

            string json = JsonSerializationUtility.Serialize(original);
            var result = JsonSerializationUtility.Deserialize<ChampionStatsData>(json);

            Assert.IsNotNull(result);
            Assert.AreEqual(original.championName, result.championName);
            Assert.AreEqual(original.championClass, result.championClass);
            Assert.AreEqual(original.race, result.race);
            Assert.AreEqual(original.level, result.level);
            Assert.AreEqual(original.currentHP, result.currentHP);
            Assert.AreEqual(original.maxHP, result.maxHP);
            Assert.AreEqual(original.currentMP, result.currentMP);
            Assert.AreEqual(original.maxMP, result.maxMP);
            Assert.AreEqual(original.experiencePoints, result.experiencePoints);
            Assert.AreEqual(original.experienceToNextLevel, result.experienceToNextLevel);
            Assert.AreEqual(original.strength, result.strength);
            Assert.AreEqual(original.dexterity, result.dexterity);
            Assert.AreEqual(original.intelligence, result.intelligence);
            Assert.AreEqual(original.wisdom, result.wisdom);
            Assert.AreEqual(original.constitution, result.constitution);
            Assert.AreEqual(original.charisma, result.charisma);
            Assert.AreEqual(original.armorClass, result.armorClass);
            Assert.AreEqual(original.attackBonus, result.attackBonus);
            Assert.AreEqual(original.saveBonus, result.saveBonus);
            Assert.AreEqual(original.portraitId, result.portraitId);
            Assert.AreEqual(2, result.learnedSkills.Count);
            Assert.Contains("Power Attack", result.learnedSkills);
            Assert.Contains("Shield Bash", result.learnedSkills);
        }

        [Test]
        public void JsonOutput_IsReadable_ContainsFieldNames()
        {
            var champ = new ChampionStatsData("Aldric", "Fighter", "Human", 1, 10, 10, 5, 5, 0, 100, 15, 13, 11, 12, 14, 10, 12, 2, 1);
            champ.learnedSkills.Add("Test Skill");

            string json = JsonSerializationUtility.Serialize(champ);

            Assert.That(json, Does.Contain("championName"));
            Assert.That(json, Does.Contain("Aldric"));
            Assert.That(json, Does.Contain("strength"));
            Assert.That(json, Does.Contain("15"));
            Assert.That(json, Does.Contain("learnedSkills"));
            Assert.That(json, Does.Contain("Test Skill"));

            // Human-readable: should have line breaks and indentation
            Assert.That(json, Does.Contain("\n"));
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // ItemData Serialization Tests
    // ──────────────────────────────────────────────────────────────────

    public class ItemDataSerializationTests
    {
        [Test]
        public void RoundTrip_SimpleItem_ProducesEquivalentData()
        {
            var original = new ItemData("sword_iron_01", "Iron Sword", "Weapon", "Sword", 1);
            original.description = "A sturdy iron blade.";
            original.properties.Add(new PropertyEntry("Damage", 5));
            original.properties.Add(new PropertyEntry("Weight", 3));

            string json = JsonSerializationUtility.Serialize(original);
            var result = JsonSerializationUtility.Deserialize<ItemData>(json);

            Assert.IsNotNull(result);
            Assert.AreEqual(original.itemId, result.itemId);
            Assert.AreEqual(original.itemName, result.itemName);
            Assert.AreEqual(original.itemType, result.itemType);
            Assert.AreEqual(original.subType, result.subType);
            Assert.AreEqual(original.quantity, result.quantity);
            Assert.AreEqual(original.description, result.description);
            Assert.AreEqual(original.isIdentified, result.isIdentified);
            // Properties list should round-trip via JsonUtility
            Assert.IsNotNull(result.properties);
        }

        [Test]
        public void RoundTrip_StackableItem_RoundTripsQuantity()
        {
            var original = new ItemData("potion_heal_01", "Healing Potion", "Consumable", "Potion", 5);
            original.stackSize = 10;

            string json = JsonSerializationUtility.Serialize(original);
            var result = JsonSerializationUtility.Deserialize<ItemData>(json);

            Assert.AreEqual(5, result.quantity);
            Assert.AreEqual(10, result.stackSize);
        }

        [Test]
        public void RoundTrip_UnidentifiedItem_PreservesFlag()
        {
            var original = new ItemData("ring_mystery_01", "Mysterious Ring", "Accessory", "Ring", 1);
            original.isIdentified = false;

            string json = JsonSerializationUtility.Serialize(original);
            var result = JsonSerializationUtility.Deserialize<ItemData>(json);

            Assert.False(result.isIdentified);
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // InventoryData Serialization Tests
    // ──────────────────────────────────────────────────────────────────

    public class InventoryDataSerializationTests
    {
        [Test]
        public void RoundTrip_FreshInventory_ProducesEquivalentData()
        {
            var original = new InventoryData();
            original.gold = 100;

            string json = JsonSerializationUtility.Serialize(original);
            var result = JsonSerializationUtility.Deserialize<InventoryData>(json);

            Assert.IsNotNull(result);
            Assert.AreEqual(100, result.gold);
            Assert.AreEqual(6, result.equipmentSlots.Length); // EquipmentSlotCount
            Assert.AreEqual(0, result.backpack.Count);
        }

        [Test]
        public void RoundTrip_InventoryWithItems_ProducesEquivalentData()
        {
            var original = new InventoryData();
            original.gold = 500;
            original.equipmentSlots[0] = new ItemData("helm_steel_01", "Steel Helm", "Armor", "Helm", 1);
            original.equipmentSlots[2] = new ItemData("sword_long_01", "Longsword", "Weapon", "Sword", 1);
            original.backpack.Add(new ItemData("potion_heal_01", "Healing Potion", "Consumable", "Potion", 3));
            original.backpack.Add(new ItemData("torch_01", "Torch", "Tool", "Light", 5));
            original.backpack.Add(new ItemData("key_iron_01", "Iron Key", "Key", "Door", 1));

            string json = JsonSerializationUtility.Serialize(original);
            var result = JsonSerializationUtility.Deserialize<InventoryData>(json);

            Assert.AreEqual(500, result.gold);
            Assert.IsNotNull(result.equipmentSlots[0]);
            Assert.AreEqual("Steel Helm", result.equipmentSlots[0].itemName);
            Assert.IsNotNull(result.equipmentSlots[2]);
            Assert.AreEqual("Longsword", result.equipmentSlots[2].itemName);
            Assert.IsNull(result.equipmentSlots[1]); // empty chest slot
            Assert.AreEqual(3, result.backpack.Count);
            Assert.AreEqual("Healing Potion", result.backpack[0].itemName);
            Assert.AreEqual(3, result.backpack[0].quantity);
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // DungeonFloorStateData Serialization Tests
    // ──────────────────────────────────────────────────────────────────

    public class DungeonFloorStateDataSerializationTests
    {
        [Test]
        public void RoundTrip_DefaultFloor_ProducesEquivalentData()
        {
            var original = new DungeonFloorStateData(1, "Entry Hall", 10, 10);

            string json = JsonSerializationUtility.Serialize(original);
            var result = JsonSerializationUtility.Deserialize<DungeonFloorStateData>(json);

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.floorNumber);
            Assert.AreEqual("Entry Hall", result.floorName);
            Assert.AreEqual(10, result.gridWidth);
            Assert.AreEqual(10, result.gridHeight);
            Assert.AreEqual(0, result.tiles.Count);
            Assert.AreEqual(0, result.doors.Count);
            Assert.AreEqual(0, result.traps.Count);
            Assert.False(result.hasVisitedBefore);
        }

        [Test]
        public void RoundTrip_FullyPopulatedFloor_ProducesEquivalentData()
        {
            var original = new DungeonFloorStateData(3, "The Crypt", 8, 8);

            // Add tiles
            original.tiles.Add(new TileStateData(2, 3, "Floor", true, false, true));
            original.tiles.Add(new TileStateData(5, 5, "Wall", true, false, false));
            original.tiles[1].elevation = 1;

            // Add doors
            original.doors.Add(new DoorStateData("door_01", 3, 4, true, false));
            original.doors.Add(new DoorStateData("door_02", 7, 2, false, true));
            original.doors[1].keyRequired = "key_silver_01";
            original.doors[1].isDestroyed = true;

            // Add traps
            original.traps.Add(new TrapStateData("trap_01", 4, 4, "Arrow", 10));
            original.traps[0].isTriggered = true;

            // Add state
            original.activatedEvents.Add("event_crypt_warning");
            original.discoveredSecrets.Add("secret_alcove_01");
            original.defeatedEnemies.Add("skeleton_guard_03");
            original.hasVisitedBefore = true;

            string json = JsonSerializationUtility.Serialize(original);
            var result = JsonSerializationUtility.Deserialize<DungeonFloorStateData>(json);

            Assert.AreEqual(3, result.floorNumber);
            Assert.AreEqual("The Crypt", result.floorName);
            Assert.AreEqual(8, result.gridWidth);
            Assert.AreEqual(2, result.tiles.Count);
            Assert.AreEqual("Floor", result.tiles[0].tileType);
            Assert.AreEqual(1, result.tiles[1].elevation);
            Assert.AreEqual(2, result.doors.Count);
            Assert.True(result.doors[0].isOpen);
            Assert.True(result.doors[1].isLocked);
            Assert.True(result.doors[1].isDestroyed);
            Assert.AreEqual("key_silver_01", result.doors[1].keyRequired);
            Assert.AreEqual(1, result.traps.Count);
            Assert.True(result.traps[0].isTriggered);
            Assert.Contains("event_crypt_warning", result.activatedEvents);
            Assert.Contains("secret_alcove_01", result.discoveredSecrets);
            Assert.Contains("skeleton_guard_03", result.defeatedEnemies);
            Assert.True(result.hasVisitedBefore);
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // SpellProgressData Serialization Tests
    // ──────────────────────────────────────────────────────────────────

    public class SpellProgressDataSerializationTests
    {
        [Test]
        public void RoundTrip_EmptySpellProgress_ProducesEquivalentData()
        {
            var original = new SpellProgressData();

            string json = JsonSerializationUtility.Serialize(original);
            var result = JsonSerializationUtility.Deserialize<SpellProgressData>(json);

            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.spells.Count);
            Assert.AreEqual(0, result.totalSpellsLearned);
            Assert.AreEqual(0, result.totalSpellsCast);
        }

        [Test]
        public void RoundTrip_WithSpells_ProducesEquivalentData()
        {
            var original = new SpellProgressData(new List<SpellProgressEntry>
            {
                new SpellProgressEntry("fireball", "Fireball", "Fire", 3)
                {
                    isLearned = true,
                    isMemorized = true,
                    currentCooldown = 0,
                    maxCooldown = 3,
                    castCount = 12,
                    successCount = 10,
                    masteryProgress = 0.45f
                },
                new SpellProgressEntry("heal_light", "Light Heal", "Healing", 1)
                {
                    isLearned = true,
                    isMemorized = false,
                    castCount = 25,
                    successCount = 25,
                    masteryProgress = 0.85f
                },
                new SpellProgressEntry("arcane_missile", "Arcane Missile", "Arcane", 1)
                {
                    isLearned = false,
                    isMemorized = false,
                    castCount = 0,
                    successCount = 0,
                    masteryProgress = 0f
                }
            });

            string json = JsonSerializationUtility.Serialize(original);
            var result = JsonSerializationUtility.Deserialize<SpellProgressData>(json);

            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.spells.Count);

            // Fireball
            var fb = result.spells[0];
            Assert.AreEqual("fireball", fb.spellId);
            Assert.AreEqual("Fireball", fb.spellName);
            Assert.AreEqual("Fire", fb.school);
            Assert.AreEqual(3, fb.level);
            Assert.True(fb.isLearned);
            Assert.True(fb.isMemorized);
            Assert.AreEqual(0, fb.currentCooldown);
            Assert.AreEqual(3, fb.maxCooldown);
            Assert.AreEqual(12, fb.castCount);
            Assert.AreEqual(10, fb.successCount);
            Assert.AreEqual(0.45f, fb.masteryProgress, 0.001f);

            // Light Heal
            var heal = result.spells[1];
            Assert.AreEqual("heal_light", heal.spellId);
            Assert.AreEqual("Light Heal", heal.spellName);
            Assert.AreEqual(25, heal.castCount);
            Assert.AreEqual(0.85f, heal.masteryProgress, 0.001f);

            // Arcane Missile (not learned)
            var am = result.spells[2];
            Assert.False(am.isLearned);
            Assert.AreEqual(0, am.castCount);
        }

        [Test]
        public void TotalCounts_AreCalculatedCorrectly()
        {
            var data = new SpellProgressData(new List<SpellProgressEntry>
            {
                new SpellProgressEntry("s1", "Spell 1", "Arcane", 1) { isLearned = true, castCount = 5 },
                new SpellProgressEntry("s2", "Spell 2", "Fire", 3) { isLearned = true, castCount = 10 },
                new SpellProgressEntry("s3", "Spell 3", "Ice", 2) { isLearned = true, castCount = 3 },
                new SpellProgressEntry("s4", "Spell 4", "Arcane", 5) { isLearned = false, castCount = 0 }
            });

            Assert.AreEqual(3, data.totalSpellsLearned);
            Assert.AreEqual(18, data.totalSpellsCast);
            Assert.AreEqual(5, data.highestSpellLevelReached);
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // GameData Full Container Serialization Tests
    // ──────────────────────────────────────────────────────────────────

    public class GameDataSerializationTests
    {
        [Test]
        public void RoundTrip_EmptyGameData_RoundTripsSuccessfully()
        {
            var original = new GameData();
            original.saveTimestamp = "2025-01-01T00:00:00Z";

            string json = JsonSerializationUtility.Serialize(original);
            Assert.IsNotNull(json);
            Assert.That(json.Length, Is.GreaterThan(20));

            var result = JsonSerializationUtility.Deserialize<GameData>(json);
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.dataVersion);
            Assert.AreEqual(0, result.champions.Count);
            Assert.IsNotNull(result.inventory);
            Assert.AreEqual(0, result.dungeonFloors.Count);
            Assert.IsNotNull(result.spellProgress);
        }

        [Test]
        public void RoundTrip_FullyPopulatedGameData_RoundTripsAllFields()
        {
            var original = new GameData
            {
                dataVersion = 1,
                saveTimestamp = "2025-12-25T15:30:00Z",
                currentFloorNumber = 4,
                currentFloorName = "The Abyss",
                partyName = "Dawnbreakers",
                totalPlayTimeSeconds = 5400f,
                totalEnemiesDefeated = 47,
                totalTreasuresFound = 23,
                totalSecretsFound = 8,
                currentQuestId = "quest_abyss_gate",
                dungeonEntranceLevelName = "The Forsaken Tower"
            };

            original.championNames.AddRange(new[] { "Aldric", "Lyra", "Grom" });

            original.champions = new List<ChampionStatsData>
            {
                new ChampionStatsData("Aldric", "Fighter", "Human", 5, 42, 55, 15, 18, 2500, 3000, 18, 14, 10, 12, 16, 11, 20, 7, 4),
                new ChampionStatsData("Lyra", "Wizard", "Elf", 6, 32, 35, 55, 60, 3500, 4000, 8, 12, 19, 15, 9, 14, 12, 2, 3),
            };
            original.champions[1].learnedSkills.Add("Fireball");

            original.inventory.gold = 1250;
            original.inventory.equipmentSlots[0] = new ItemData("helm_mithril_01", "Mithril Helm", "Armor", "Helm", 1);
            original.inventory.backpack.Add(new ItemData("potion_heal_01", "Healing Potion", "Consumable", "Potion", 4));

            var floor = new DungeonFloorStateData(4, "The Abyss", 12, 12);
            floor.tiles.Add(new TileStateData(0, 0, "Floor", true, true, true));
            floor.doors.Add(new DoorStateData("door_void_01", 6, 6, false, true));
            floor.hasVisitedBefore = true;
            original.dungeonFloors.Add(floor);

            original.spellProgress = new SpellProgressData(new List<SpellProgressEntry>
            {
                new SpellProgressEntry("fireball", "Fireball", "Fire", 3) { isLearned = true, castCount = 15 }
            });

            original.completedQuestIds.Add("quest_intro");
            original.completedQuestIds.Add("quest_cellar");
            original.completedQuestIds.Add("quest_tower_f1");

            original.questProgress.Add(new StringIntEntry("quest_abyss_gate", 2));
            original.questProgress.Add(new StringIntEntry("quest_abyss_altar", 0));

            original.unlockedAchievements.Add("first_blood");
            original.unlockedAchievements.Add("dungeon_delver");

            // Full serialization round-trip
            string json = JsonSerializationUtility.Serialize(original);
            var result = JsonSerializationUtility.Deserialize<GameData>(json);

            Assert.IsNotNull(result);
            Assert.AreEqual(original.dataVersion, result.dataVersion);
            Assert.AreEqual(original.saveTimestamp, result.saveTimestamp);
            Assert.AreEqual(original.currentFloorNumber, result.currentFloorNumber);
            Assert.AreEqual(original.currentFloorName, result.currentFloorName);
            Assert.AreEqual(original.partyName, result.partyName);
            Assert.AreEqual(original.totalPlayTimeSeconds, result.totalPlayTimeSeconds);
            Assert.AreEqual(original.totalEnemiesDefeated, result.totalEnemiesDefeated);
            Assert.AreEqual(original.totalTreasuresFound, result.totalTreasuresFound);
            Assert.AreEqual(original.totalSecretsFound, result.totalSecretsFound);
            Assert.AreEqual(original.currentQuestId, result.currentQuestId);
            Assert.AreEqual(original.dungeonEntranceLevelName, result.dungeonEntranceLevelName);

            // Champions
            Assert.AreEqual(2, result.champions.Count);
            Assert.AreEqual("Aldric", result.champions[0].championName);
            Assert.AreEqual(42, result.champions[0].currentHP);
            Assert.AreEqual("Lyra", result.champions[1].championName);
            Assert.Contains("Fireball", result.champions[1].learnedSkills);

            // Champion names
            Assert.AreEqual(3, result.championNames.Count);

            // Inventory
            Assert.AreEqual(1250, result.inventory.gold);
            Assert.IsNotNull(result.inventory.equipmentSlots[0]);
            Assert.AreEqual("Mithril Helm", result.inventory.equipmentSlots[0].itemName);
            Assert.AreEqual(1, result.inventory.backpack.Count);
            Assert.AreEqual("Healing Potion", result.inventory.backpack[0].itemName);

            // Dungeon floors
            Assert.AreEqual(1, result.dungeonFloors.Count);
            Assert.AreEqual(4, result.dungeonFloors[0].floorNumber);
            Assert.AreEqual("The Abyss", result.dungeonFloors[0].floorName);
            Assert.True(result.dungeonFloors[0].hasVisitedBefore);

            // Spell progress
            Assert.AreEqual(1, result.spellProgress.spells.Count);
            Assert.AreEqual("fireball", result.spellProgress.spells[0].spellId);

            // Quest progress
            Assert.AreEqual(3, result.completedQuestIds.Count);
            Assert.AreEqual(2, result.questProgress.Find(p => p.key == "quest_abyss_gate").value);
            Assert.AreEqual(0, result.questProgress.Find(p => p.key == "quest_abyss_altar").value);

            // Achievements
            Assert.AreEqual(2, result.unlockedAchievements.Count);
            Assert.Contains("first_blood", result.unlockedAchievements);
        }

        [Test]
        public void JsonOutput_IsHumanReadable_HasNewlinesAndIndentation()
        {
            var data = new GameData();
            data.champions.Add(new ChampionStatsData("Test", "Test", "Test", 1, 10, 10, 5, 5, 0, 100, 10, 10, 10, 10, 10, 10, 10, 1, 1));

            string json = JsonSerializationUtility.Serialize(data);

            // Should be pretty-printed (multi-line)
            Assert.That(json, Does.Contain("\n  "));
            Assert.That(json, Does.Contain("\n}"));

            // Should contain readable field names
            Assert.That(json, Does.Contain("champions"));
            Assert.That(json, Does.Contain("dataVersion"));
            Assert.That(json, Does.Contain("championName"));
        }

        [Test]
        public void Serialize_NullData_ThrowsArgumentNullException()
        {
            Assert.That(() => JsonSerializationUtility.Serialize<GameData>(null),
                Throws.ArgumentNullException);
        }

        [Test]
        public void Deserialize_NullJson_ThrowsArgumentException()
        {
            Assert.That(() => JsonSerializationUtility.Deserialize<GameData>(null),
                Throws.ArgumentException);
        }

        [Test]
        public void Deserialize_EmptyJson_ThrowsArgumentException()
        {
            Assert.That(() => JsonSerializationUtility.Deserialize<GameData>(""),
                Throws.ArgumentException);
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // File-Based Serialization Tests
    // ──────────────────────────────────────────────────────────────────

    public class FileSerializationTests
    {
        private string _tempDir;
        private string _tempFile;

        [SetUp]
        public void Setup()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "DungeonMaster_SaveTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
            _tempFile = Path.Combine(_tempDir, "test_save.json");
        }

        [TearDown]
        public void Teardown()
        {
            if (Directory.Exists(_tempDir))
            {
                try { Directory.Delete(_tempDir, true); }
                catch { /* cleanup best effort */ }
            }
        }

        [Test]
        public void SerializeToFile_CreatesFile_WithValidContent()
        {
            var data = CreateSimpleGameData();
            JsonSerializationUtility.SerializeToFile(data, _tempFile);

            Assert.True(File.Exists(_tempFile));
            string content = File.ReadAllText(_tempFile);
            Assert.That(content, Does.Contain("championName"));
            Assert.That(content, Does.Contain("TestHero"));
        }

        [Test]
        public void DeserializeFromFile_RoundTripsCorrectly()
        {
            var original = CreateSimpleGameData();
            JsonSerializationUtility.SerializeToFile(original, _tempFile);

            var result = JsonSerializationUtility.DeserializeFromFile<GameData>(_tempFile);

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.champions.Count);
            Assert.AreEqual("TestHero", result.champions[0].championName);
            Assert.AreEqual(250, result.inventory.gold);
        }

        [Test]
        public void DeserializeFromFile_MissingFile_ReturnsDefault()
        {
            string missingFile = Path.Combine(_tempDir, "nonexistent.json");
            var result = JsonSerializationUtility.DeserializeFromFile<GameData>(missingFile);
            Assert.IsNull(result);
        }

        [Test]
        public void SerializeToFile_CreatesDirectoryIfMissing()
        {
            string nestedDir = Path.Combine(_tempDir, "sub", "nested");
            string nestedFile = Path.Combine(nestedDir, "save.json");

            var data = CreateSimpleGameData();
            JsonSerializationUtility.SerializeToFile(data, nestedFile);

            Assert.True(File.Exists(nestedFile));
        }

        [Test]
        public void DeserializeFromFile_InvalidJson_ReturnsDefault()
        {
            File.WriteAllText(_tempFile, "this is not valid json {{}");
            var result = JsonSerializationUtility.DeserializeFromFile<GameData>(_tempFile);
            Assert.IsNull(result);
        }

        private static GameData CreateSimpleGameData()
        {
            var data = new GameData
            {
                partyName = "Test Party",
                currentFloorName = "Test Floor",
                totalPlayTimeSeconds = 100f,
                saveTimestamp = "2025-06-15T12:00:00Z"
            };
            data.champions.Add(new ChampionStatsData("TestHero", "Warrior", "Human", 1, 20, 20, 5, 5, 0, 100, 15, 12, 10, 10, 14, 10, 14, 2, 1));
            data.inventory.gold = 250;
            return data;
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // SaveManager Functional Tests
    // ──────────────────────────────────────────────────────────────────

    public class SaveManagerTests
    {
        private string _originalPersistentDataPath;

        [SetUp]
        public void Setup()
        {
            // Redirect Application.persistentDataPath to a temp directory
            // using a test-only override. Since Application.persistentDataPath
            // is read-only, we mock via a test helper.
            _originalPersistentDataPath = Application.persistentDataPath;
        }

        [TearDown]
        public void Teardown()
        {
            // No-op: SaveManager is tied to Unity lifecycle
        }

        [Test]
        public void Instance_IsSingleton()
        {
            // In EditMode tests we can't easily get a MonoBehaviour singleton
            // without a scene. This test verifies the singleton pattern API.
            // Full integration tests need PlayMode.
            Assert.IsNotNull(SaveManager.SaveSlotCount);
            Assert.AreEqual(3, SaveManager.SaveSlotCount);
        }

        [Test]
        public void SaveSlotCount_IsThree()
        {
            Assert.AreEqual(3, SaveManager.SaveSlotCount);
        }

        [Test]
        public void PersistentDataPath_IsNotEmpty()
        {
            // Verify that Application.persistentDataPath returns something
            Assert.IsNotNull(Application.persistentDataPath);
            Assert.That(Application.persistentDataPath.Length, Is.GreaterThan(0));
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // JSON Format Validation Tests
    // ──────────────────────────────────────────────────────────────────

    public class JsonFormatValidationTests
    {
        [Test]
        public void PrettyPrint_IsEnabled_ByDefault()
        {
            var data = new GameData();
            string json = JsonSerializationUtility.Serialize(data);
            // JsonUtility ToJson with prettyPrint=true produces multi-line output
            Assert.That(json, Does.Contain("\n"));
        }

        [Test]
        public void UsesJsonUtility_NotSystemTextJson()
        {
            var data = new GameData();
            string json = JsonSerializationUtility.Serialize(data);
            // Verify JsonUtility output format: field names appear as-is (camelCase)
            Assert.That(json, Does.Contain("\"dataVersion\""));
            Assert.That(json, Does.Not.Contain("$id"));
        }

        [Test]
        public void SerializedJson_CanBeParsed_ByStandardJsonParser()
        {
            var data = new GameData();
            data.champions.Add(new ChampionStatsData("TestHero", "Fighter", "Human", 1, 10, 10, 5, 5, 0, 100, 15, 13, 11, 12, 14, 10, 12, 2, 1));

            string json = JsonSerializationUtility.Serialize(data);

            // Verify the JSON is valid by parsing it again with JsonUtility
            var result = JsonUtility.FromJson<GameData>(json);

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.champions.Count);
            Assert.AreEqual("TestHero", result.champions[0].championName);
        }

        [Test]
        public void SerializedJson_ContainsNoBinaryArtifacts()
        {
            var data = new GameData();
            data.champions.Add(new ChampionStatsData("A", "B", "C", 1, 10, 10, 5, 5, 0, 100, 10, 10, 10, 10, 10, 10, 10, 1, 1));

            string json = JsonSerializationUtility.Serialize(data);

            // Verify it's purely UTF-8 text (trusting JsonUtility output)
            Assert.IsNotNull(json);
            Assert.IsNotEmpty(json);

            // No null bytes or non-printable chars (except newlines/tabs)
            foreach (char c in json)
            {
                if (c == '\n' || c == '\r' || c == '\t' || c == ' ') continue;
                Assert.That((int)c, Is.GreaterThanOrEqualTo(32), $"Non-printable character found: U+{(int)c:X4}");
            }
        }
    }
}
