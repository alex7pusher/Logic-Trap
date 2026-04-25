using System;
using System.Collections.Generic;
using Newtonsoft.Json;


namespace Modules.Segmentation.Core
{
	[Serializable]
	public class SegmentationData
	{
		[JsonProperty("values")] private Dictionary<string, char> _abTests = new();

		public bool IsParticipating (string testId, out char segmentId)
		{
			return _abTests.TryGetValue(testId, out segmentId);
		}

		public void ParticipateInTest (string testId, char segmentId)
		{
			_abTests[testId] = segmentId;
		}

		public void Clear ()
		{
			_abTests.Clear();
		}
	}
}
