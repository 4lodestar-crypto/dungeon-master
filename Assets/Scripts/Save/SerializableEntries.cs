using System;

namespace DungeonMaster.Save
{
    /// <summary>
    /// Serializable key-value pair for JsonUtility (which doesn't support Dictionary).
    /// </summary>
    [Serializable]
    public struct StringIntEntry
    {
        public string key;
        public int value;

        public StringIntEntry(string key, int value)
        {
            this.key = key;
            this.value = value;
        }
    }

    /// <summary>
    /// Serializable key-value pair for item properties.
    /// </summary>
    [Serializable]
    public struct PropertyEntry
    {
        public string key;
        public int value;

        public PropertyEntry(string key, int value)
        {
            this.key = key;
            this.value = value;
        }
    }
}
