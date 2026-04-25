using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Ads;
using Modules.Analytics.AppMetrica;
using Modules.Analytics.Core;

namespace SeekAndSort.Runtime.Analytics.Events.Ads
{
	[UsedImplicitly]
	public class AdRevenuePaidAnalyticsEvent : AnalyticsEvent
	{
		public AdRevenuePaidAnalyticsEvent (AnalyticsDispatcher dispatcher) : base(dispatcher) {}

		public void Dispatch (string adType, AdRevenueInfo revenueInfo)
		{
			const string eventId = "ad_revenue";

			Dictionary<string, object> parameters = new() {
				["type"]     = adType,
				["currency"] = revenueInfo.Currency,
				["amount"]   = revenueInfo.Revenue
			};

			this.DispatchToAppMetrica(eventId, parameters);
		}
	}
}
