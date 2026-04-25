using System;
using Modules.ScreenshotCapture.Runtime;
using UnityEngine;


namespace Modules.ScreenshotCapture
{
	internal static class Scheduler
	{
		internal static event Action<ScreenshotData> ScreenshotScheduled;

		public static void ScheduleScreenshot (ScreenshotData data)
		{
			if (ScreenshotScheduled == null || ScreenshotScheduled.GetInvocationList().Length == 0)
			{
				Debug.Log("Active Screenshot Capture component not found in the scene.");
				return;
			}

			ScreenshotScheduled?.Invoke(data);
		}
	}
}
