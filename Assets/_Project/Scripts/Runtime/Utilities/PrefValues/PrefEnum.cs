using System;
using JetBrains.Annotations;
using UnityEngine;

namespace SeekAndSort.Runtime.Utilities.PrefValues
{
	[PublicAPI]
	public class PrefEnum<TEnum> : PrefValue<TEnum> where TEnum : struct, Enum
	{
		public PrefEnum (string key, TEnum defaultValue) : base(key, defaultValue) {}

		protected override TEnum RetrieveValue ()
		{
			return Enum.TryParse(PlayerPrefs.GetString(Key), out TEnum result)
				? result
				: DefaultValue;
		}

		protected override void StoreValue (TEnum value)
		{
			PlayerPrefs.SetString(Key, value.ToString());
		}
	}
}
