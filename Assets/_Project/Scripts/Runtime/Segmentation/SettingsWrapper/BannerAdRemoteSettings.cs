using System;
using Modules.Segmentation.Core;
using SeekAndSort.Runtime.Ads.Settings;

namespace SeekAndSort.Runtime.Segmentation.SettingsWrapper
{
    [Serializable]
    public class BannerAdRemoteSettings : RemoteSettingsWrapper<BannerAdSettings>
    {
        public override string RemoteKey => "banner_ad_settings";
    }
}