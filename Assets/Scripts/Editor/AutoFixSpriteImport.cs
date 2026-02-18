using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;

[InitializeOnLoad]
public class AutoFixSpriteImport
{
    static AutoFixSpriteImport()
    {
        EditorApplication.delayCall += FixSwordAuraSprite;
    }

    static void FixSwordAuraSprite()
    {
        string path = "Assets/Sprites/Weapon/SwordAura.png";

        if (!System.IO.File.Exists(path))
            return;

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null && importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.filterMode = FilterMode.Bilinear;
            importer.alphaIsTransparency = true;

            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();

            Debug.Log("[AutoFix] Sword Aura sprite import settings fixed!");
        }
    }
}
#endif
