using System;
using System.Collections.Generic;

namespace DungeonMaster.Save
{
    /// <summary>
    /// Serializable state of a single tile.
    /// </summary>
    [Serializable]
    public class TileStateData
    {
        public int x;
        public int y;
        public string tileType;       // Floor, Wall, Door, Trap, Stairs, Water, Lava, etc.
        public bool isExplored;
        public bool isVisible;
        public bool isWalkable;
        public int elevation;
        public string surfaceEffect;  // None, Poison, Fire, Healing, etc.

        public TileStateData() { }

        public TileStateData(int tileX, int tileY, string type, bool explored, bool visible, bool walkable)
        {
            x = tileX;
            y = tileY;
            tileType = type;
            isExplored = explored;
            isVisible = visible;
            isWalkable = walkable;
            elevation = 0;
            surfaceEffect = "None";
        }
    }

    /// <summary>
    /// Serializable state of a door.
    /// </summary>
    [Serializable]
    public class DoorStateData
    {
        public string doorId;
        public int tileX;
        public int tileY;
        public bool isOpen;
        public bool isLocked;
        public bool isDestroyed;
        public string keyRequired;

        public DoorStateData() { }

        public DoorStateData(string id, int x, int y, bool open, bool locked)
        {
            doorId = id;
            tileX = x;
            tileY = y;
            isOpen = open;
            isLocked = locked;
            isDestroyed = false;
            keyRequired = string.Empty;
        }
    }

    /// <summary>
    /// Serializable state of a trap.
    /// </summary>
    [Serializable]
    public class TrapStateData
    {
        public string trapId;
        public int tileX;
        public int tileY;
        public string trapType;       // Arrow, Pit, Poison, Explosion, Magic, etc.
        public bool isTriggered;
        public bool isDisarmed;
        public bool isVisible;
        public int damage;
        public string effect;

        public TrapStateData() { }

        public TrapStateData(string id, int x, int y, string type, int dmg)
        {
            trapId = id;
            tileX = x;
            tileY = y;
            trapType = type;
            isTriggered = false;
            isDisarmed = false;
            isVisible = false;
            damage = dmg;
            effect = "None";
        }
    }

    /// <summary>
    /// Serializable state of a single dungeon floor.
    /// </summary>
    [Serializable]
    public class DungeonFloorStateData
    {
        public int floorNumber;
        public string floorName;
        public int gridWidth;
        public int gridHeight;
        public List<TileStateData> tiles;
        public List<DoorStateData> doors;
        public List<TrapStateData> traps;
        public List<string> activatedEvents;      // Event IDs that have been triggered
        public List<string> discoveredSecrets;     // Secret IDs that have been found
        public List<string> defeatedEnemies;       // Enemy instance IDs that have been killed
        public bool hasVisitedBefore;

        public DungeonFloorStateData()
        {
            tiles = new List<TileStateData>();
            doors = new List<DoorStateData>();
            traps = new List<TrapStateData>();
            activatedEvents = new List<string>();
            discoveredSecrets = new List<string>();
            defeatedEnemies = new List<string>();
        }

        public DungeonFloorStateData(int floor, string name, int width, int height)
        {
            floorNumber = floor;
            floorName = name;
            gridWidth = width;
            gridHeight = height;
            tiles = new List<TileStateData>();
            doors = new List<DoorStateData>();
            traps = new List<TrapStateData>();
            activatedEvents = new List<string>();
            discoveredSecrets = new List<string>();
            defeatedEnemies = new List<string>();
            hasVisitedBefore = false;
        }
    }
}
