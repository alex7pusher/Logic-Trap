using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Analytics.Core;


namespace Modules.Analytics.AppMetrica
{
	[PublicAPI]
	public static class AnalyticsEventExtensions
	{
		public static void DispatchToAppMetrica (
			this AnalyticsEvent self,
			string eventId,
			IReadOnlyDictionary<string, object> parameters = null,
			bool log = true
		) => self.DispatchInternal(eventId, AppMetricaAdapter.AdapterId, parameters, log);
	}
}
