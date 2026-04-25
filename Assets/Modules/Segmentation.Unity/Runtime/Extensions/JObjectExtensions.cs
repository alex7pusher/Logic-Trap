using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Modules.Segmentation.Core;
using Newtonsoft.Json.Linq;


namespace Modules.Segmentation.Unity.Extensions
{
	internal static class JObjectExtensions
	{
		private const string DefaultSegmentPropertyName = "default"; // TODO Refactor: делать проверку без учёта регистра

		internal static bool TryGetDefaultSegment (this JObject jObject, out SegmentInfo segment)
		{
			if (jObject.TryGetValue(DefaultSegmentPropertyName, out JToken jToken))
			{
				segment = SegmentInfo.Default(jToken);
				return true;
			}

			segment = null;
			return false;
		}

		internal static bool TryGetSegments (this JObject jObject, out IReadOnlyList<SegmentInfo> segments)
		{
			segments = GetSegments(jObject).ToList();

			return segments.Count > 0;
		}

		private static IEnumerable<SegmentInfo> GetSegments (JObject jObject)
		{
			const string segmentNamePattern = @"^[\w]+:[a-zA-Z]$";

			Regex regex = new(segmentNamePattern);

			foreach (JProperty property in jObject.Properties())
			{
				if (regex.IsMatch(property.Name))
				{
					yield return SegmentInfo.Parse(property);
				}
			}
		}
	}
}
