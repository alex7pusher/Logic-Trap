using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using UnityEngine;


namespace Modules.Segmentation.Core
{
	public readonly struct AbTestConfig
	{
		public   string TestId        {get; private init;}
		internal bool   NewcomersOnly {get; private init;}
		internal char[] SegmentIds    {get; private init;}

		private static AbTestConfig Empty => default;

		public static AbTestConfig Parse (JProperty property)
		{
			const string pattern = @"^\+?[A-Za-z]+$";

			Regex  regex  = new Regex(pattern);
			string testId = property.Name;
			string value  = property.Value.ToString();

			if (!regex.IsMatch(value))
			{
				Debug.LogError($"Invalid configuration '{value}' for test '{testId}'");
				return Empty;
			}

			bool newcomersOnly = !value.StartsWith('+');

			char[] segmentIds = value[(newcomersOnly ? 0 : 1)..]
			                    .ToUpperInvariant()
			                    .ToCharArray();

			return new AbTestConfig {
				TestId        = testId,
				NewcomersOnly = newcomersOnly,
				SegmentIds    = segmentIds
			};
		}

		public bool SegmentIdsMatch (IReadOnlyList<SegmentInfo> segments)
		{
			Dictionary<char, SegmentInfo> segmentsMap = segments.ToDictionary(static segment => segment.SegmentId);

			foreach (char segmentId in SegmentIds)
			{
				if (segmentsMap.ContainsKey(segmentId) == false)
				{
					Debug.LogError($"Segment '{segmentId.ToString()}' is missing for remote key '{segments[0].TestId}'");

					return false;
				}
			}

			return true;
		}
	}
}
