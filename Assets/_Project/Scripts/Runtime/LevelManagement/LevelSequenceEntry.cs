using System;
using UnityEngine;

namespace SeekAndSort.Runtime.LevelManagement
{
	[Serializable]
	internal class LevelSequenceEntry
	{
		[SerializeField] private string        _id;
		[SerializeField] private LevelSequence _sequence;

		public string        Id       => _id;
		public LevelSequence Sequence => _sequence;
	}
}