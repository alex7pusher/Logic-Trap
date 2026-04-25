using System;
using UnityEngine;


namespace Modules.Analytics.Core
{
	[Serializable]
	public sealed class DispatcherSettings
	{
		[SerializeField] private bool _suppressLogs;

		internal bool SuppressLogs => _suppressLogs;
	}
}
