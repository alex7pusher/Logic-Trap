using Modules.ScreenshotCapture.Editor;
using UnityEngine;


namespace Modules.ScreenshotCapture
{
	internal class HideOnScreenshot : MonoBehaviour
	{
		#if UNITY_EDITOR
		private void Awake ()
		{
			Debug.Log("Subscribe HideOnScreenshot to screenshot events");
			AdvancedScreenshotCapture.BeforeScreenshotTaken += Hide;
			AdvancedScreenshotCapture.AfterScreenshotTaken  += Show;
		}

		// ReSharper disable once Unity.RedundantEventFunction
		private void Start () {}

		private void OnDestroy ()
		{
			AdvancedScreenshotCapture.BeforeScreenshotTaken -= Hide;
			AdvancedScreenshotCapture.AfterScreenshotTaken  -= Show;
		}

		private void Hide ()
		{
			Debug.Log($"Hide {gameObject.name} before screenshot");
			gameObject.SetActive(false);
		}

		private void Show ()
		{
			gameObject.SetActive(true);
		}
		#endif
	}
}
