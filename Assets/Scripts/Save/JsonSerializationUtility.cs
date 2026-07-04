using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace DungeonMaster.Save
{
    /// <summary>
    /// Handles JSON serialization/deserialization for save data.
    /// Uses Unity's JsonUtility for broad compatibility (no external packages needed).
    /// </summary>
    public static class JsonSerializationUtility
    {
        /// <summary>
        /// Serialize an object to a JSON string.
        /// </summary>
        public static string Serialize<T>(T obj, bool prettyPrint = true)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj));

            return JsonUtility.ToJson(obj, prettyPrint);
        }

        /// <summary>
        /// Deserialize a JSON string back to an object.
        /// </summary>
        public static T Deserialize<T>(string json)
        {
            if (string.IsNullOrEmpty(json))
                throw new ArgumentException("JSON string cannot be null or empty", nameof(json));

            return JsonUtility.FromJson<T>(json);
        }

        /// <summary>
        /// Serialize an object to a JSON file.
        /// </summary>
        public static void SerializeToFile<T>(T obj, string filePath)
        {
            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = Serialize(obj);
            File.WriteAllText(filePath, json, Encoding.UTF8);
        }

        /// <summary>
        /// Deserialize a JSON file back to an object.
        /// Returns default(T) if file doesn't exist or is invalid.
        /// </summary>
        public static T DeserializeFromFile<T>(string filePath) where T : new()
        {
            if (!File.Exists(filePath))
                return default;

            try
            {
                string json = File.ReadAllText(filePath, Encoding.UTF8);
                return Deserialize<T>(json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Failed to deserialize {filePath}: {ex.Message}");
                return default;
            }
        }
    }
}
