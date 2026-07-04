using System;
using System.Collections.Generic;

namespace DungeonMaster.Save
{
    /// <summary>
    /// Serializable data for a single item.
    /// </summary>
    [Serializable]
    public class ItemData
    {
        public string itemId;
        public string itemName;
        public string itemType;      // Weapon, Armor, Consumable, Key, Scroll, etc.
        public string subType;       // Sword, Shield, Potion, etc.
        public int quantity;
        public int stackSize;
        public bool isIdentified;
        public string description;
        public System.Collections.Generic.List<PropertyEntry> properties;

        public ItemData()
        {
            properties = new System.Collections.Generic.List<PropertyEntry>();
        }

        public ItemData(string id, string name, string type, string sub, int qty = 1)
        {
            itemId = id;
            itemName = name;
            itemType = type;
            subType = sub;
            quantity = qty;
            stackSize = 99;
            isIdentified = true;
            description = string.Empty;
            properties = new System.Collections.Generic.List<PropertyEntry>();
        }
    }

    /// <summary>
    /// Serializable inventory data: equipment slots + backpack contents.
    /// </summary>
    [Serializable]
    public class InventoryData
    {
        public const int BackpackCapacity = 20;
        public const int EquipmentSlotCount = 6;

        // Equipment slots: index convention
        // 0 = Head, 1 = Chest, 2 = MainHand, 3 = OffHand, 4 = Feet, 5 = Accessory
        public ItemData[] equipmentSlots;
        public List<ItemData> backpack;
        public int gold;

        public InventoryData()
        {
            equipmentSlots = new ItemData[EquipmentSlotCount];
            backpack = new List<ItemData>(BackpackCapacity);
            gold = 0;
        }

        public InventoryData(ItemData[] equipment, List<ItemData> backpackItems, int goldAmount)
        {
            equipmentSlots = equipment ?? new ItemData[EquipmentSlotCount];
            backpack = backpackItems ?? new List<ItemData>(BackpackCapacity);
            gold = goldAmount;
        }
    }
}
