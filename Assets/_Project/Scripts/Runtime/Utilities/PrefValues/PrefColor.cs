using JetBrains.Annotations;
using UnityEngine;

namespace SeekAndSort.Runtime.Utilities.PrefValues
{
	[PublicAPI]
	public class PrefColor : PrefValue<Color>
	{
		public PrefColor (string key, Color defaultValue) : base(key, defaultValue) {}

		protected override Color RetrieveValue ()
		{
			return PlayerPrefs.HasKey(Key)
				? JsonUtility.FromJson<Color>(PlayerPrefs.GetString(Key))
				: DefaultValue;
		}

		protected override void StoreValue (Color value)
		{
			PlayerPrefs.SetString(Key, JsonUtility.ToJson(value));
		}
	}
}
