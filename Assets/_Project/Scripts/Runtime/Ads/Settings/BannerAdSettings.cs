using System;
using Newtonsoft.Json;
using UnityEngine;

namespace SeekAndSort.Runtime.Ads.Settings
{
    [Serializable]
    public class BannerAdSettings
    {
        [SerializeField, JsonProperty("enabled")]
        private bool _enabled;

        [Space]
        [SerializeField, Min(0), JsonProperty("start_after_levels")]
        private int _startAfterLevels;
        
        [JsonIgnore] public bool FeatureEnabled   => _enabled;
        [JsonIgnore] public int  StartAfterLevels => _startAfterLevels;
    }
}