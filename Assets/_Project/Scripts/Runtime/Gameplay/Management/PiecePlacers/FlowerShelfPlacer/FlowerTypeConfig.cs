using System;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.FlowerShelfPlacer
{
	[Serializable]
	public class FlowerTypeConfig
	{
		[SerializeField] private int _flowerTypeId;
		[SerializeField] private Sprite _flowerSprite;
		[SerializeField] private Sprite _bouquetSprite;

		public int FlowerTypeId => _flowerTypeId;
		public Sprite FlowerSprite => _flowerSprite;
		public Sprite BouquetSprite => _bouquetSprite;
	}
}
