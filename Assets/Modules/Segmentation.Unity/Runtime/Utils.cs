using System.IO;
using UnityEngine;


namespace Modules.Segmentation.Unity
{
	internal static class Utils
	{
		internal static string GetCacheFilePath ()
		{
			const string defaultCacheFile = "RemoteConfigCache.json";

			return Path.Combine(Application.persistentDataPath, defaultCacheFile);
		}

		internal static void ClearRemoteConfigCache ()
		{
			string cacheFilePath = GetCacheFilePath();

			if (File.Exists(cacheFilePath))
			{
				File.Delete(cacheFilePath);
				#if UNITY_EDITOR
				Debug.Log("Remote Config cache cleared.");
				#endif
			}
		}
	}
}
