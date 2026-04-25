namespace SeekAndSort.Runtime.Ads
{
	public readonly struct AdPlacement
	{
		public static AdPlacement MainScreen      => new("main_screen");
		public static AdPlacement GameScreen      => new("game_screen");
		public static AdPlacement PauseMenu       => new("pause_menu");
		public static AdPlacement WinScreen       => new("win_screen");
		public static AdPlacement HintBooster       => new("booster1");

		private readonly string _value;

		private AdPlacement (string value)
		{
			_value = value;
		}

		public static implicit operator string (AdPlacement placement)
		{
			return placement._value;
		}

		public override string ToString ()
		{
			return _value;
		}
	}
}
