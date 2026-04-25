using System;
using SeekAndSort.Runtime.Gameplay;
using SeekAndSort.Runtime.Utilities;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace SeekAndSort.Runtime.LevelManagement
{
	[CreateAssetMenu(menuName = ProjectUtils.ProjectName + "/Level Sequence")]
	public class LevelSequence : ScriptableObject
	{
		[SerializeField] private LevelAsset[] _levelAssets;

#if UNITY_EDITOR
		[ContextMenu("Setup")]
		private void Setup()
		{
			foreach (LevelAsset levelAsset in _levelAssets)
			{
				levelAsset.SetupId();
				EditorUtility.SetDirty(levelAsset);
				
			}
			AssetDatabase.SaveAssets();
		}
#endif

		public LevelAsset GetLevelAsset(int index)
		{
			int loopedIndex = index % _levelAssets.Length;
			return _levelAssets[loopedIndex];
		}

		public int IndexOf(LevelAsset levelAsset)
		{
			return Array.IndexOf(_levelAssets, levelAsset);
		}
	}
}