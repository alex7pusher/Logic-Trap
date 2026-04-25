namespace Modules.ScreenshotCapture.Runtime
{
	public readonly struct ScreenshotData
	{
		public string SavePath { get; }
		public int ScreenshotNumber { get; }

		public ScreenshotData(string savePath, int screenshotNumber)
		{
			SavePath = savePath;
			ScreenshotNumber = screenshotNumber;
		}
	}
}