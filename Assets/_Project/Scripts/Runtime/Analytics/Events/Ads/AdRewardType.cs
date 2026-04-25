namespace SeekAndSort.Runtime.Analytics.Events.Ads
{
	public readonly struct AdRewardType
	{
		public static AdRewardType Hint => new("hint");

		private readonly string _value;

		private AdRewardType (string value)
		{
			_value = value;
		}

		public static implicit operator string (AdRewardType rewardType)
		{
			return rewardType._value;
		}

		public override string ToString ()
		{
			return _value;
		}
	}
}