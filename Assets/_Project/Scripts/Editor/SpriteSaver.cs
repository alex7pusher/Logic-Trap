using System.IO;
using UnityEditor;
using UnityEngine;

namespace SeekAndSort.Editor
{
    public class SpriteSaver : MonoBehaviour
    {
        [ContextMenu("Save Sprite to Assets")]
        public static Sprite SaveSpriteToAssets(Sprite spriteToSave, string folderPath, string spritePath)
        {
            if (spriteToSave == null)
            {
                Debug.LogError("No sprite assigned!");
                return null;
            }
        

            // Create a temporary readable texture
            Texture2D sourceTex = spriteToSave.texture;

            if (spriteToSave.rect.width == 0 || spriteToSave.rect.height == 0)
            {
                Debug.Log($"Sprite is empty: {spritePath}");
                return null;
            }
        
            RenderTexture renderTex = RenderTexture.GetTemporary(
                sourceTex.width,
                sourceTex.height,
                0,
                RenderTextureFormat.Default,
                RenderTextureReadWrite.Linear);

            Graphics.Blit(sourceTex, renderTex);
            Texture2D readableTex = new Texture2D(
                (int)spriteToSave.rect.width, 
                (int)spriteToSave.rect.height,
                TextureFormat.RGBA32, 
                false);
            
            RenderTexture.active = renderTex;
            var pixels = sourceTex.GetPixels(
                (int)spriteToSave.rect.x, 
                (int)spriteToSave.rect.y, 
                (int)spriteToSave.rect.width, 
                (int)spriteToSave.rect.height);
    
            readableTex.SetPixels(pixels);
            readableTex.Apply();
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(renderTex);

            // Convert to PNG byte array
            byte[] pngData = readableTex.EncodeToPNG();
        
            // Define save path
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
        
            string fullPath = Path.Combine(folderPath, spritePath);
        
            // Write to file
            File.WriteAllBytes(fullPath, pngData);
        
            // Refresh the asset database
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        
            // Import the new texture and set it as a sprite
            string          assetPath = fullPath.Substring(fullPath.IndexOf("Assets"));
            TextureImporter importer  = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType         = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = spriteToSave.pixelsPerUnit;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.isReadable = true;
                importer.SaveAndReimport();
            }
        
            Debug.Log("Sprite saved to: " + fullPath);
        
            Sprite result = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            return result;
        }
    }
}