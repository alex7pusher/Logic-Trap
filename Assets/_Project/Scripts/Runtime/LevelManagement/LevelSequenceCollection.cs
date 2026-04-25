using System.Collections.Generic;
using SeekAndSort.Runtime.Utilities;
using UnityEngine;

namespace SeekAndSort.Runtime.LevelManagement
{
	[CreateAssetMenu(menuName = ProjectUtils.ConfigPath + "Level Sequences Collection")]
	public class LevelSequenceCollection : ScriptableObject
	{
		[SerializeField] private List<LevelSequenceEntry> _entries;
        
		internal LevelSequence GetLevelSequence(string id)
		{
			foreach (var entry in _entries)
			{
				if (entry.Id == id)
				{
					return entry.Sequence;
				}
			}

			Debug.LogWarning($"Level sequence with ID '{id}' not found.");
			return null;
		}
	}
}