using System;
using UnityEngine;

namespace SeekAndSort.Runtime.Ads.Settings
{
    [Serializable]
    public class AdsCommonSettings
    {
        [field: SerializeField] public bool IsLoggingEnabled { get; private set; }
    }
}