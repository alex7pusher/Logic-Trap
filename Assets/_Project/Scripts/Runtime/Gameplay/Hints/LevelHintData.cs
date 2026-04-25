using System;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Hints
{
	/// <summary>
	/// Конфигурация подсказок для уровня
	/// </summary>
	[Serializable]
	public class LevelHintData
	{
		[SerializeField] private string _levelId;
		[SerializeField] private Sprite[] _hintSprites;

		public string LevelId => _levelId;
		public Sprite[] HintSprites => _hintSprites;

		public int HintsCount => _hintSprites?.Length ?? 0;

		public LevelHintData(string levelId, Sprite[] hintSprites)
		{
			_levelId = levelId;
			_hintSprites = hintSprites;
		}

		public Sprite GetHintSprite(int index)
		{
			if (_hintSprites == null || index < 0 || index >= _hintSprites.Length)
			{
				return null;
			}

			return _hintSprites[index];
		}
	}
}