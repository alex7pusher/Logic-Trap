using System.Collections.Generic;
using System.Text;
using JetBrains.Annotations;
using UnityEngine;


namespace Modules.Analytics.Core
{
	[PublicAPI]
	public abstract class AnalyticsEvent
	{
		private readonly AnalyticsDispatcher _dispatcher;

		protected AnalyticsEvent (AnalyticsDispatcher dispatcher)
		{
			_dispatcher = dispatcher;
		}

		public void DispatchInternal (
			string evenId,
			AdapterId adapterId,
			IReadOnlyDictionary<string, object> args = null,
			bool log = true
		)
		{
			_dispatcher.Dispatch(evenId, adapterId, args);

			if (log) Log(evenId, args);
		}

		private void Log (string eventId, IReadOnlyDictionary<string, object> args)
		{
			if (_dispatcher.SuppressLogs) return;

			StringBuilder message = new();

			message.AppendLine($"[Event: {eventId}]");

			if (args?.Count > 0)
			{
				message.AppendLine("Params:");

				foreach ((string key, object value) in args)
				{
					message.AppendLine($"{key} : {value}");
				}
			}

			Debug.Log(message.ToString());
		}
	}
}
