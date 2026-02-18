using UnityEngine;
using UnityEditor;

public class FixSpriteImport
{
    [MenuItem("Tools/Fix Sword Aura Sprite Import")]
    public static void FixSwordAuraImport()
    {
        string path = "Assets/Sprites/Weapon/SwordAura.png";

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            Debug.Log("Sword Aura sprite import settings fixed!");
        }
        else
        {
            Debug.LogError("Could not find texture at: " + path);
        }
    }
}
