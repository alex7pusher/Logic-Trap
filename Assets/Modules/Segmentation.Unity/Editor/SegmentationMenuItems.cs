using System.IO;
using UnityEditor;


namespace Modules.Segmentation.Unity.Editor
{
	internal static class SegmentationMenuItems
	{
		[MenuItem("Modules/Segmentation/Open Remote Config Cache", isValidateFunction: true)]
		internal static bool CanOpenCachedRemoteConfigData ()
		{
			return File.Exists(Utils.GetCacheFilePath());
		}

		[MenuItem("Modules/Segmentation/Clear Remote Config Cache", isValidateFunction: true)]
		internal static bool CanClearRemoteConfigCache ()
		{
			return File.Exists(Utils.GetCacheFilePath());
		}

		[MenuItem("Modules/Segmentation/Open Remote Config Cache", priority = 0)]
		internal static void OpenCachedRemoteConfigData ()
		{
			string cacheFilePath = Utils.GetCacheFilePath();

			if (File.Exists(cacheFilePath))
			{
				EditorUtility.OpenWithDefaultApp(cacheFilePath);
			}
		}

		[MenuItem("Modules/Segmentation/Clear Remote Config Cache", priority = 11)]
		internal static void ClearRemoteConfigCache () => Utils.ClearRemoteConfigCache();
	}
}
