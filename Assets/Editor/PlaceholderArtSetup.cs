using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Dungeon Master V0 — Placeholder Art Material Setup
/// Run this after importing the PNG placeholder textures into Unity.
/// It creates material assets with proper URP Lit shader settings
/// and sets up sprite import settings for UI elements.
///
/// HOW TO USE:
/// 1. Import the Assets/Art/ folder into Unity (or copy the PNGs there)
/// 2. Select Assets > Dungeon Master > Setup Placeholder Art Materials
/// 3. Materials will be created under Assets/Art/Materials/
///
/// REPLACEMENT GUIDE:
/// When real art is ready, replace the PNGs in Assets/Art/ with the same
/// filenames, then re-run this script to refresh materials.
/// </summary>
public class PlaceholderArtSetup : EditorWindow
{
    private const string ArtRoot = "Assets/Art";
    private const string MatRoot = "Assets/Art/Materials";

    [MenuItem("Assets/Dungeon Master/Setup Placeholder Art Materials")]
    public static void SetupAllMaterials()
    {
        EnsureDirectory(MatRoot);

        // ── TILE MATERIALS ───────────────────────────────────────────────
        SetupTileMaterial("Tiles/Floor/dm_floor_00", "Mat_Floor_00", "_BaseMap");
        SetupTileMaterial("Tiles/Floor/dm_floor_01", "Mat_Floor_01", "_BaseMap");
        SetupTileMaterial("Tiles/Floor/dm_floor_02", "Mat_Floor_02", "_BaseMap");
        SetupTileMaterial("Tiles/Floor/dm_floor_03", "Mat_Floor_03", "_BaseMap");

        SetupTileMaterial("Tiles/Wall/dm_wall_N", "Mat_Wall_N", "_BaseMap");
        SetupTileMaterial("Tiles/Wall/dm_wall_E", "Mat_Wall_E", "_BaseMap");
        SetupTileMaterial("Tiles/Wall/dm_wall_S", "Mat_Wall_S", "_BaseMap");
        SetupTileMaterial("Tiles/Wall/dm_wall_W", "Mat_Wall_W", "_BaseMap");

        SetupTileMaterial("Tiles/Door/dm_door_closed", "Mat_Door_Closed", "_BaseMap");
        SetupTileMaterial("Tiles/Door/dm_door_open", "Mat_Door_Open", "_BaseMap");
        SetupTileMaterial("Tiles/Door/dm_door_locked", "Mat_Door_Locked", "_BaseMap");
        SetupTileMaterial("Tiles/Door/dm_door_arch", "Mat_Door_Arch", "_BaseMap");

        SetupTileMaterial("Tiles/Teleporter/dm_teleporter_idle", "Mat_Teleporter_Idle", "_BaseMap");
        SetupTileMaterial("Tiles/Teleporter/dm_teleporter_active", "Mat_Teleporter_Active", "_BaseMap");
        SetupTileMaterial("Tiles/Teleporter/dm_teleporter_blue", "Mat_Teleporter_Blue", "_BaseMap");
        SetupTileMaterial("Tiles/Teleporter/dm_teleporter_red", "Mat_Teleporter_Red", "_BaseMap");

        SetupTileMaterial("Tiles/PressurePlate/dm_pressureplate_unpressed", "Mat_PressurePlate_Unpressed", "_BaseMap");
        SetupTileMaterial("Tiles/PressurePlate/dm_pressureplate_pressed", "Mat_PressurePlate_Pressed", "_BaseMap");
        SetupTileMaterial("Tiles/PressurePlate/dm_pressureplate_trapped", "Mat_PressurePlate_Trapped", "_BaseMap");
        SetupTileMaterial("Tiles/PressurePlate/dm_pressureplate_solved", "Mat_PressurePlate_Solved", "_BaseMap");

        // ── UI SPRITE MATERIALS ──────────────────────────────────────────
        SetupUISprite("UI/SpellPanel/spell_panel_bg");
        SetupUISprite("UI/Inventory/inventory_slot");
        SetupUISprite("UI/Buttons/btn_normal");
        SetupUISprite("UI/Buttons/btn_hover");
        SetupUISprite("UI/Buttons/btn_pressed");
        SetupUISprite("UI/Runes/rune_fire");
        SetupUISprite("UI/Runes/rune_water");
        SetupUISprite("UI/Runes/rune_earth");
        SetupUISprite("UI/Runes/rune_air");
        SetupUISprite("UI/Bars/health_bg");
        SetupUISprite("UI/Bars/stamina_bg");
        SetupUISprite("UI/Bars/health_fill");
        SetupUISprite("UI/Bars/stamina_fill");

        // ── CHAMPION SCREEN ──────────────────────────────────────────────
        SetupUISprite("Champion/champion_stat_screen");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[PlaceholderArtSetup] All placeholder materials created/updated.");
    }

    private static void SetupTileMaterial(string texturePath, string matName, string textureProperty)
    {
        string texFullPath = $"{ArtRoot}/{texturePath}.png";
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texFullPath);
        if (tex == null)
        {
            Debug.LogWarning($"[PlaceholderArtSetup] Texture not found: {texFullPath}");
            return;
        }

        // Configure texture import for tile use
        string texMetaPath = texFullPath;
        TextureImporter importer = AssetImporter.GetAtPath(texMetaPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }

        // Find or create material
        string matPath = $"{MatRoot}/{matName}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            // Use URP Lit shader (or Fallback Lit if URP not installed)
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ??
                            Shader.Find("Standard");
            if (shader == null)
            {
                Debug.LogError("[PlaceholderArtSetup] No suitable shader found!");
                return;
            }
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, matPath);
        }

        mat.SetTexture(textureProperty, tex);
        mat.SetFloat("_Smoothness", 0.1f);
        mat.SetFloat("_Metallic", 0.0f);
        EditorUtility.SetDirty(mat);
    }

    private static void SetupUISprite(string texturePath)
    {
        string texFullPath = $"{ArtRoot}/{texturePath}.png";
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texFullPath);
        if (tex == null)
        {
            Debug.LogWarning($"[PlaceholderArtSetup] Texture not found: {texFullPath}");
            return;
        }

        // Configure texture import for UI/Sprite use
        TextureImporter importer = AssetImporter.GetAtPath(texFullPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.sRGBTexture = true;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
    }

    private static void EnsureDirectory(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string dirName = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, dirName);
        }
    }
}
