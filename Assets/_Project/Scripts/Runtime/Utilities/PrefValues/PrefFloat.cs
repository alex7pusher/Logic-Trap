using JetBrains.Annotations;
using UnityEngine;

namespace SeekAndSort.Runtime.Utilities.PrefValues
{
	[PublicAPI]
	public class PrefFloat : PrefValue<float>
	{
		public PrefFloat (string key, float defaultValue) : base(key, defaultValue) {}

		protected override float RetrieveValue ()
		{
			return PlayerPrefs.GetFloat(Key, DefaultValue);
		}

		protected override void StoreValue (float value)
		{
			PlayerPrefs.SetFloat(Key, value);
		}
	}
}
