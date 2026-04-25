using JetBrains.Annotations;
using SeekAndSort.Runtime.Ads.Settings;
using UnityEngine;

namespace SeekAndSort.Runtime.Ads
{
    [UsedImplicitly]
    public class AdsLogger
    {
        private readonly AdsCommonSettings _settings;
        
        public AdsLogger(AdsCommonSettings settings)
        {
            _settings = settings;
        }

        public void Log(string message)
        {
            if (_settings.IsLoggingEnabled)
                Debug.Log(message);
        }
        
        public void LogWarning(string message)
        {
            if (_settings.IsLoggingEnabled)
                Debug.LogWarning(message);
        }
    }
}