using System;
using Newtonsoft.Json;

namespace SeekAndSort.Runtime.PersistentData
{
	/// <summary>
	/// Прогресс использования подсказок для конкретного уровня
	/// </summary>
	[Serializable]
	public class LevelHintProgress
	{
		[JsonProperty("level_id")] private string _levelId;
		[JsonProperty("unlocked_hint_index")] private int _unlockedHintIndex = -1; // -1 означает что ни одна подсказка не открыта

		[JsonIgnore] public string LevelId => _levelId;
		[JsonIgnore] public int UnlockedHintIndex => _unlockedHintIndex;
		[JsonIgnore] public bool HasAnyUnlockedHint => _unlockedHintIndex >= 0;

		public LevelHintProgress()
		{
		}

		public LevelHintProgress(string levelId)
		{
			_levelId = levelId;
			_unlockedHintIndex = -1;
		}

		public void UnlockHint(int hintIndex)
		{
			if (hintIndex > _unlockedHintIndex)
			{
				_unlockedHintIndex = hintIndex;
			}
		}

		public bool IsHintUnlocked(int hintIndex)
		{
			return hintIndex <= _unlockedHintIndex;
		}
	}
}