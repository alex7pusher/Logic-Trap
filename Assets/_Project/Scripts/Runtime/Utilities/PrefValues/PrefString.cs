using JetBrains.Annotations;
using UnityEngine;

namespace SeekAndSort.Runtime.Utilities.PrefValues
{
	[PublicAPI]
	public class PrefString : PrefValue<string>
	{
		public PrefString (string key, string defaultValue) : base(key, defaultValue) {}

		public bool IsNullOrEmpty => string.IsNullOrEmpty(Value);

		protected override string RetrieveValue ()
		{
			return PlayerPrefs.GetString(Key, DefaultValue);
		}

		protected override void StoreValue (string value)
		{
			PlayerPrefs.SetString(Key, value);
		}
	}
}
