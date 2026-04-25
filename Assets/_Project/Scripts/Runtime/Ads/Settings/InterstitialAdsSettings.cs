using System;
using Newtonsoft.Json;
using UnityEngine;

namespace SeekAndSort.Runtime.Ads.Settings
{
	[Serializable]
	public class InterstitialAdsSettings
	{
		[SerializeField, JsonProperty("enabled")]
		private bool _enabled;

		[Space]
		[SerializeField, Min(0), JsonProperty("start_after_levels")]
		private int _startAfterLevels;

		[SerializeField, Min(0), JsonProperty("timeout")]
		private int _timeout;

		[JsonIgnore] public bool FeatureEnabled   => _enabled;
		[JsonIgnore] public int  StartAfterLevels => _startAfterLevels;
		[JsonIgnore] public int  Timeout          => _timeout;
	}
}
