using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using UnityEngine;

namespace DungeonMaster.Save
{
    /// <summary>
    /// Handles JSON serialization/deserialization for save data.
    /// Defaults to System.Text.Json for full dictionary/collection support
    /// with pretty-printing for human readability during development.
    /// Falls back to Unity's JsonUtility for compatibility.
    /// </summary>
    public static class JsonSerializationUtility
    {
        /// <summary>
        /// Whether to use JsonUtility (Unity's built-in) instead of System.Text.Json.
        /// System.Text.Json handles dictionaries; JsonUtility does not.
        /// </summary>
        public static bool UseJsonUtility { get; set; } = false;

        /// <summary>
        /// Whether to pretty-print JSON (human-readable, for development).
        /// </summary>
        public static bool PrettyPrint { get; set; } = true;

        /// <summary>
        /// System.Text.Json serializer options configured for save data.
        /// </summary>
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            IncludeFields = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
        };

        /// <summary>
        /// Serialize an object to a JSON string.
        /// </summary>
        public static string Serialize<T>(T obj)
        {
            if (UseJsonUtility)
            {
                return JsonUtility.ToJson(obj, PrettyPrint);
            }

            if (obj == null)
                throw new ArgumentNullException(nameof(obj));

            return JsonSerializer.Serialize(obj, JsonOptions);
        }

        /// <summary>
        /// Deserialize a JSON string back to an object.
        /// </summary>
        public static T Deserialize<T>(string json)
        {
            if (string.IsNullOrEmpty(json))
                throw new ArgumentException("JSON string cannot be null or empty", nameof(json));

            if (UseJsonUtility)
            {
                return JsonUtility.FromJson<T>(json);
            }

            return JsonSerializer.Deserialize<T>(json, JsonOptions);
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
