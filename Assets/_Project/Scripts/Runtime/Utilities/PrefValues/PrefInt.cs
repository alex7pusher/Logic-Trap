using JetBrains.Annotations;
using UnityEngine;

namespace SeekAndSort.Runtime.Utilities.PrefValues
{
	[PublicAPI]
	public class PrefInt : PrefValue<int>
	{
		public PrefInt (string key, int defaultValue) : base(key, defaultValue) {}

		protected override int RetrieveValue ()
		{
			return PlayerPrefs.GetInt(Key, DefaultValue);
		}

		protected override void StoreValue (int value)
		{
			PlayerPrefs.SetInt(Key, value);
		}
	}
}
