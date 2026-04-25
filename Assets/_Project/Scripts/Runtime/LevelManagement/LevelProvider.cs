using UnityEngine;

namespace SeekAndSort.Runtime.LevelManagement
{
	public class LevelProvider
	{
		private readonly LevelSequenceCollection _levelSequenceCollection;
		private readonly LevelSequenceSettings   _sequenceSettings;
		
		private LevelSequence                    _cachedSequence;

		public LevelProvider(
			LevelSequenceCollection levelSequenceCollection,
			LevelSequenceSettings   sequenceSettings)
		{
			_levelSequenceCollection = levelSequenceCollection;
			_sequenceSettings        = sequenceSettings;
		}

		public LevelSequence GetLevelSequence()
		{
			if (_cachedSequence != null)
			{
				return _cachedSequence;
			}

			string sequenceId = _sequenceSettings.SequenceId;
			if (string.IsNullOrEmpty(sequenceId))
			{
				Debug.LogError("LevelProvider: SequenceId is null or empty in LevelSequenceSettings.");
				return null;
			}

			LevelSequence sequence = _levelSequenceCollection.GetLevelSequence(sequenceId);

			_cachedSequence = sequence;
			return _cachedSequence;
		}
	}
}