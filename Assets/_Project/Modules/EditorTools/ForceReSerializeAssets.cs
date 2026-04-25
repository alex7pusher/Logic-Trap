using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;


namespace Modules.EditorTools
{
	public class ForceReSerializeAssets : Editor
	{
		[MenuItem("Tools/Force Re-Serialize Assets")]
		private static void DoForAll ()
		{
			bool result = EditorUtility.DisplayDialog(
				"Force Re-Serialize Assets",
				"Are you sure you want to re-serialize all assets in the project?",
				"Yes",
				"Cancel"
			);

			if (result == false)
				return;

			string[] guids = AssetDatabase.FindAssets(string.Empty, new[] { "Assets" });

			ReSerializeAssetsByGuid(guids.ToList());
		}

		[MenuItem("Assets/Force Re-Serialize", false, 1000)]
		private static void DoForSelected (MenuCommand command)
		{
			Object[] selection = Selection.GetFiltered<Object>(SelectionMode.Assets);

			bool result = EditorUtility.DisplayDialog(
				"Force Re-Serialize Assets",
				"Are you sure you want to re-serialize the selected asset(s)?",
				"Yes",
				"Cancel"
			);

			if (result == false)
				return;

			List<string> assetPaths = new List<string>();

			foreach (string path in selection.Select(AssetDatabase.GetAssetPath))
			{
				assetPaths.Add(path);

				if (Directory.Exists(path) == false)
					continue;

				string[] guids = AssetDatabase.FindAssets(string.Empty, new[] { path });

				assetPaths.AddRange(guids.Select(AssetDatabase.GUIDToAssetPath));
			}

			ReSerializeAssetsByPath(assetPaths);
		}

		private static void ReSerializeAssetsByGuid (List<string> guids)
		{
			HashSet<string> assetPaths = new HashSet<string>();

			foreach (string guid in guids)
			{
				if (string.IsNullOrEmpty(guid))
					continue;

				string assetPath = AssetDatabase.GUIDToAssetPath(guid);

				if (string.IsNullOrEmpty(assetPath))
					continue;

				assetPaths.Add(assetPath);
			}

			ReSerializeAssetsByPath(assetPaths.ToList());
		}

		private static void ReSerializeAssetsByPath (List<string> assetPaths)
		{
			bool isSuccessful = true;

			foreach (string assetPath in assetPaths)
			{
				try
				{
					AssetDatabase.ForceReserializeAssets(new[] { assetPath });
				} catch (Exception e)
				{
					isSuccessful = false;

					Debug.LogException(new Exception($"Failed to re-serialize '{assetPath}'.", e));
					break;
				}
			}

			if (isSuccessful == false)
				return;

			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();

			EditorApplication.delayCall += () => Debug.Log($"{assetPaths.Count.ToString()} assets re-serialized.");
		}
	}
}
