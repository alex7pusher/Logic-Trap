using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Modules.Analytics.Core.Interfaces;
using UnityEngine;


namespace Modules.Analytics.Core
{
	[PublicAPI]
	public sealed class AnalyticsDispatcher
	{
		private readonly Dictionary<AdapterId, IAnalyticsAdapter> _adapters;

		public bool SuppressLogs {get;}

		public AnalyticsDispatcher (DispatcherSettings settings, IEnumerable<IAnalyticsAdapter> adapters)
		{
			IAnalyticsAdapter[] adaptersArray = adapters.ToArray();

			CheckAdaptersForDuplicateIds(adaptersArray);

			_adapters = adaptersArray.ToDictionary(static adapter => adapter.Id);

			SuppressLogs = settings.SuppressLogs || !Debug.isDebugBuild;
		}

		private void CheckAdaptersForDuplicateIds (IAnalyticsAdapter[] adapters)
		{
			HashSet<AdapterId> adapterIds = new();

			foreach (IAnalyticsAdapter adapter in adapters)
			{
				if (!adapterIds.Add(adapter.Id))
				{
					throw new ArgumentException($"{nameof(AnalyticsDispatcher)}: Duplicate adapter id found: {adapter.Id}");
				}
			}
		}

		public void Dispatch (string eventId, AdapterId adapterId, IReadOnlyDictionary<string, object> args = null)
		{
			if (!TryGetAdapter(adapterId, out IAnalyticsAdapter adapter)) return;

			adapter.Dispatch(eventId, args);
		}

		private bool TryGetAdapter (AdapterId adapterId, out IAnalyticsAdapter adapter)
		{
			if (_adapters.TryGetValue(adapterId, out adapter))
			{
				return true;
			}

			Debug.LogWarning($"No adapter found with id: {adapterId.ToString()}");

			return false;
		}
	}
}
