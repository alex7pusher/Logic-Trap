using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace Modules.Segmentation.Core
{
	public class AbTest
	{
		private readonly SegmentInfo                   _defaultSegment;
		private readonly Dictionary<char, SegmentInfo> _segments;

		public string TestId        {get; private init;}
		public string RemoteKey     {get; private init;}
		public bool   NewcomersOnly {get; private init;}
		public char[] SegmentIds    {get; private init;}

		public AbTest (
			AbTestConfig config,
			string remoteKey,
			SegmentInfo defaultSegment,
			IReadOnlyList<SegmentInfo> segments
		)
		{
			TestId          = config.TestId;
			RemoteKey       = remoteKey;
			NewcomersOnly   = config.NewcomersOnly;
			_defaultSegment = defaultSegment;
			_segments       = segments.ToDictionary(static s => s.SegmentId);
			SegmentIds      = config.SegmentIds;
		}

		public char GetRandomSegmentId ()
		{
			return SegmentIds[Random.Range(0, SegmentIds.Length)];
		}

		public SegmentInfo GetSegment (char segmentId)
		{
			_segments.TryGetValue(segmentId, out SegmentInfo segment);

			return segment;
		}

		public bool TryGetSegment (char segmentId, out SegmentInfo segmentInfo)
		{
			return _segments.TryGetValue(segmentId, out segmentInfo);
		}
	}
}
