using System.IO;
using UnityEditor;
using UnityEngine;

namespace SeekAndSort.Editor
{
	public static class TextureSaver
	{
		public static Sprite SaveSpriteToAsset2(Sprite sprite, string path)
		{
			Sprite spriteInstance = Object.Instantiate(sprite);
			AssetDatabase.CreateAsset(spriteInstance, path);
			
			AssetDatabase.WriteImportSettingsIfDirty(path);
			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();

			Sprite result = AssetDatabase.LoadAssetAtPath<Sprite>(path);
			return result;
		}
		
		public static Sprite SaveTextureAsAsset (Texture2D texture, string assetPath)
		{
			byte[] pngData = texture.EncodeToPNG();

			if (pngData != null)
			{
				File.WriteAllBytes(assetPath, pngData);

				AssetDatabase.ImportAsset(assetPath);

				TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;

				if (importer)
				{
					importer.textureType         = TextureImporterType.Sprite;
					importer.spriteImportMode    = SpriteImportMode.Single;
					importer.textureCompression  = TextureImporterCompression.Uncompressed;
					importer.spritePixelsPerUnit = 1;
					importer.filterMode          = FilterMode.Point;
					AssetDatabase.WriteImportSettingsIfDirty(assetPath);
					AssetDatabase.Refresh();
				}
			} else
			{
				Debug.LogError("Failed to encode texture to PNG");
			}
			
			Sprite result = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
			return result;
		}
	}
}