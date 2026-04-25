namespace SeekAndSort.Runtime.Analytics.Events.Ads
{
	public readonly struct InterstitialAdType
	{
		public static InterstitialAdType Regular => new("regular");
		public static InterstitialAdType AdBreak => new("ad_break");

		private readonly string _value;

		private InterstitialAdType (string value)
		{
			_value = value;
		}

		public override string ToString ()
		{
			return _value;
		}
	}
}
