#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;


namespace SeekAndSort.Editor
{
	public static class AssetsUtils
	{
		public static void DeleteAllAssetsInFolder<TAsset> (string folderPath) where TAsset : Object
		{
			if (!AssetDatabase.IsValidFolder(folderPath))
			{
				Debug.Log($"Path {folderPath} is not valid");
				return;
			}
		
			string[] assetGuids = AssetDatabase.FindAssets("", new[] { folderPath });

			foreach (string guid in assetGuids)
			{
				string assetPath = AssetDatabase.GUIDToAssetPath(guid);
				TAsset asset     = AssetDatabase.LoadAssetAtPath<TAsset>(assetPath);

				if (asset)
				{
					AssetDatabase.DeleteAsset(assetPath);
				}
			}

			AssetDatabase.Refresh();
		}
	}
}
#endif
