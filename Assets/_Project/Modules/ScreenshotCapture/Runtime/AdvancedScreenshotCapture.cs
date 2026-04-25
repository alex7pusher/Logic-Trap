using System;
using System.IO;
using Modules.ScreenshotCapture.Runtime;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace Modules.ScreenshotCapture.Editor
{
	public class AdvancedScreenshotCapture : MonoBehaviour
	{
		private bool _screenshotScheduled;
		private ScreenshotData _data;

		internal static event Action BeforeScreenshotTaken;
		internal static event Action AfterScreenshotTaken;

		internal static void InvokeBeforeScreenshotTaken()
		{
			BeforeScreenshotTaken?.Invoke();
		}

		internal static void InvokeAfterScreenshotTaken()
		{
			AfterScreenshotTaken?.Invoke();
		}

		private void OnEnable()
		{
			Scheduler.ScreenshotScheduled += ScheduleScreenshot;
		}

		private void OnDisable()
		{
			Scheduler.ScreenshotScheduled -= ScheduleScreenshot;
		}

		private void ScheduleScreenshot(ScreenshotData data)
		{
			_data = data;
			InvokeBeforeScreenshotTaken();

			_screenshotScheduled = true;
		}
		
		private void OnPostRender()
		{
#if UNITY_EDITOR
			if (!_screenshotScheduled)
			{
				return;
			}

			_screenshotScheduled = false;

			string directory = _data.SavePath;
			int number = _data.ScreenshotNumber;
			
			if (!Directory.Exists(directory))
			{
				Directory.CreateDirectory(directory);
			}
			
			string filename = $"{directory}/{ScreenshotDataProvider.ScreenshotName}_{number}.png";
			if (number < 0)
			{
				filename = $"{directory}/screenshot_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png";
			}
			
			ScreenCapture.CaptureScreenshot(filename);
			
			EditorApplication.delayCall += () =>
			{
				InvokeAfterScreenshotTaken();
				Debug.Log($"Screenshot saved to: {filename}");
			};
#endif
		}
	}
}

