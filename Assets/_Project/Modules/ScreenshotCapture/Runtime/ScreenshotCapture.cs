// using System;
// using System.IO;
// using UnityEngine;
//
// namespace Modules.ScreenshotCapture
// {
// 	[RequireComponent(typeof(Camera))]
// 	internal class ScreenshotCapture : MonoBehaviour
// 	{
// #if UNITY_EDITOR
// 		[SerializeField, Range(0, 2)] private int _upscaleFactor = 1;
//
// 		internal static event Action BeforeScreenshotTaken;
// 		internal static event Action AfterScreenshotTaken;
//
// 		private bool _screenshotScheduled;
//
// 		internal static void InvokeBeforeScreenshotTaken()
// 		{
// 			BeforeScreenshotTaken?.Invoke();
// 		}
//
// 		internal static void InvokeAfterScreenshotTaken()
// 		{
// 			AfterScreenshotTaken?.Invoke();
// 		}
//
// 		private void OnEnable()
// 		{
// 			Scheduler.ScreenshotScheduled += ScheduleScreenshot;
// 		}
//
// 		private void OnDisable()
// 		{
// 			Scheduler.ScreenshotScheduled -= ScheduleScreenshot;
// 		}
//
// 		private void ScheduleScreenshot()
// 		{
// 			InvokeBeforeScreenshotTaken();
//
// 			_screenshotScheduled = true;
// 		}
//
// 		private void OnPostRender()
// 		{
// 			if (!_screenshotScheduled)
// 			{
// 				return;
// 			}
//
// 			_screenshotScheduled = false;
//
// 			CaptureScreenshot(_upscaleFactor, out string filename);
//
// 			Debug.Log($"Screenshot saved to: {filename}");
//
// 			InvokeAfterScreenshotTaken();
// 		}
//
// 		private static void CaptureScreenshot(int upscaleFactor, out string filename)
// 		{
// 			const string directory = "Screenshots";
//
// 			if (!Directory.Exists(directory))
// 			{
// 				Directory.CreateDirectory(directory);
// 			}
//
// 			filename = $"{directory}/screenshot_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png";
//
// 			ScreenCapture.CaptureScreenshot(filename, upscaleFactor);
// 		}
// #endif
// 	}
// }