using System.IO;
using System.Text.RegularExpressions;
using Modules.ScreenshotCapture.Runtime;
using UnityEditor;

namespace Modules.ScreenshotCapture.Editor
{
	internal static class CaptureScreenshotHotkey
	{
		[MenuItem("Tools/Take Screenshot &s")]
		internal static void Do()
		{
			int number = -1;
			if (ScreenshotSettings.Instance.UseLevelName)
			{
				number = GetNextScreenshotNumber(ScreenshotDataProvider.ScreenshotName, ScreenshotSettings.Instance.SavePath);
			}
			
			Scheduler.ScheduleScreenshot(new ScreenshotData(ScreenshotSettings.Instance.SavePath, number));
		}
		
		private static int GetNextScreenshotNumber(string screenshotName, string directory)
		{
			if (!Directory.Exists(directory))
			{
				return 1;
			}
			
			string[] files = Directory.GetFiles(directory, "*.png");
			
			if (files.Length == 0)
			{
				return 1;
			}
			
			string pattern = $"^{Regex.Escape(screenshotName)}_(\\d+)\\.png$";
			Regex regex = new Regex(pattern);
			
			int maxNumber = 0;
			
			foreach (string file in files)
			{
				string fileName = Path.GetFileName(file);
				Match match = regex.Match(fileName);
				
				if (match.Success)
				{
					int currentNumber = int.Parse(match.Groups[1].Value);
					if (currentNumber > maxNumber)
					{
						maxNumber = currentNumber;
					}
				}
			}
			
			return maxNumber + 1;
		}
	}
}
