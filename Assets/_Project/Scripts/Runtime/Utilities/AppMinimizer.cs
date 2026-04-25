using JetBrains.Annotations;
using UnityEngine;

namespace SeekAndSort.Runtime.Utilities
{
    [PublicAPI]
    public class AppMinimizer
    {
        public static void Minimize ()
        {
#if UNITY_EDITOR
            Debug.LogWarning("App Minimized!");
#endif

            if (Application.platform != RuntimePlatform.Android)
                return;

            AndroidJavaClass  player   = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            activity.Call<bool>("moveTaskToBack", true);
        }
    }
}