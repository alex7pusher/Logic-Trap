using Newtonsoft.Json.Linq;


namespace Modules.Segmentation.Core
{
	public class SegmentInfo
	{
		private const char Separator = ':';

		public   string TestId;
		internal char   SegmentId;

		private SegmentInfo () {}

		public string Json {get; private init;}

		public static SegmentInfo Default (JToken jToken)
		{
			return new SegmentInfo { Json = jToken.ToString() };
		}

		public static SegmentInfo Parse (JProperty property)
		{
			string[] parts = property.Name.Split(Separator);

			return new SegmentInfo {
				TestId    = parts[0],
				SegmentId = parts[1].ToUpperInvariant()[0],
				Json      = property.Value.ToString()
			};
		}
	}
}
