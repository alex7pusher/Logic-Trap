using System;
using Modules.Segmentation.Core;
using SeekAndSort.Runtime.Ads.Settings;

namespace SeekAndSort.Runtime.Segmentation.SettingsWrapper
{
    [Serializable]
    public class InterstitialAdsRemoteSettings : RemoteSettingsWrapper<InterstitialAdsSettings>
    {
        public override string RemoteKey => "interstitial_settings";
    }
}