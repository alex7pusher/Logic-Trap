using System.Collections.Generic;
using System.Linq;
using SeekAndSort.Runtime.Utilities;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Hints
{
	/// <summary>
	/// Конфигурация всех подсказок для уровней
	/// </summary>
	[CreateAssetMenu(fileName = "Hints Config", menuName = ProjectUtils.ProjectName + "/Hints/Hints Config")]
	public class HintsConfig : ScriptableObject
	{
		[SerializeField] private List<LevelHintData> _levelHints = new List<LevelHintData>();

#if UNITY_EDITOR
		public void SetHints(List<LevelHintData> hints)
		{
			_levelHints = hints;
		}
#endif
		
		public LevelHintData GetHintsForLevel(string levelId)
		{
			return _levelHints.FirstOrDefault(hint => hint.LevelId == levelId);
		}

		public bool HasHintsForLevel(string levelId)
		{
			return GetHintsForLevel(levelId) != null;
		}
	}
}