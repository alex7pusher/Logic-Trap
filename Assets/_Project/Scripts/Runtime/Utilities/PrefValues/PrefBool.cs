using JetBrains.Annotations;
using UnityEngine;

namespace SeekAndSort.Runtime.Utilities.PrefValues
{
	[PublicAPI]
	public class PrefBool : PrefValue<bool>
	{
		public PrefBool (string key, bool defaultValue) : base(key, defaultValue) {}

		protected override bool RetrieveValue ()
		{
			return PlayerPrefs.GetInt(Key, DefaultValue ? 1 : 0) == 1;
		}

		protected override void StoreValue (bool value)
		{
			PlayerPrefs.SetInt(Key, value ? 1 : 0);
		}
	}
}
