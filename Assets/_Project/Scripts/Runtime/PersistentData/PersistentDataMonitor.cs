using System;
using JetBrains.Annotations;
using Modules.ApplicationStatusMonitor;
using UnityEngine;

namespace SeekAndSort.Runtime.PersistentData
{
	[UsedImplicitly]
	public class PersistentDataMonitor : IDisposable
	{
		private readonly UserData             _userData;
		private readonly IAppStatusMonitor    _appStatusMonitor;

		public PersistentDataMonitor (
			UserData                      userData,
			IAppStatusMonitor             appStatusMonitor
		)
		{
			_userData             = userData;
			_appStatusMonitor     = appStatusMonitor;
		}

		public void Initialize ()
		{
			_appStatusMonitor.AppPaused    += SavePersistentData;
			_appStatusMonitor.AppUnfocused += SavePersistentData;
			_appStatusMonitor.AppQuit      += SavePersistentData;
		}

		private void SavePersistentData ()
		{
			Debug.Log("Persistent data saved");

			_userData.Save();
		}

		public void Dispose ()
		{
			_appStatusMonitor.AppPaused    -= SavePersistentData;
			_appStatusMonitor.AppUnfocused -= SavePersistentData;
			_appStatusMonitor.AppQuit      -= SavePersistentData;
		}
	}
}