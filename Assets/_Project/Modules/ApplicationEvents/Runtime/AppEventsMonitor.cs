using System;
using UnityEngine;


namespace Modules.ApplicationEvents
{
	public sealed class AppEventsMonitor : MonoBehaviour, IAppEventsMonitor, IDisposable
	{
		public event Action AppPaused;
		public event Action AppUnpaused;

		public event Action AppFocused;
		public event Action AppUnfocused;

		public event Action AppQuit;

		private void OnApplicationPause (bool pauseStatus)
		{
			if (pauseStatus)
			{
				AppPaused?.Invoke();
			} else
			{
				AppUnpaused?.Invoke();
			}
		}

		private void OnApplicationFocus (bool hasFocus)
		{
			if (hasFocus)
			{
				AppFocused?.Invoke();
			} else
			{
				AppUnfocused?.Invoke();
			}
		}

		private void OnApplicationQuit ()
		{
			AppQuit?.Invoke();
		}

		public void Dispose ()
		{
			AppPaused    = null;
			AppUnpaused  = null;
			AppFocused   = null;
			AppUnfocused = null;
			AppQuit      = null;
		}
	}
}
