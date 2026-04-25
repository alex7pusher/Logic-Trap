using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Analytics.Core;
using Modules.Analytics.Core.Interfaces;
using Newtonsoft.Json;
using UnityEngine;


namespace Modules.Analytics.AppMetrica
{
	[PublicAPI]
	public sealed class AppMetricaAdapter : IAnalyticsAdapter
	{
		public static AdapterId AdapterId = new AdapterId("AppMetrica");

		public AdapterId Id => AdapterId;

		public void Dispatch (string eventId, IReadOnlyDictionary<string, object> args = null)
		{
			if (Io.AppMetrica.AppMetrica.IsActivated() == false)
			{
				Debug.LogWarning("AppMetrica is not activated");

				return;
			}

			string json = args == null
				? "{}"
				: JsonConvert.SerializeObject(args);

			Io.AppMetrica.AppMetrica.ReportEvent(eventId, json);
		}
	}
}
