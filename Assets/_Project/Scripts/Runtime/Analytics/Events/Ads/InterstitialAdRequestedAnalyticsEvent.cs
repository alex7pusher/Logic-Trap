using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Analytics.AppMetrica;
using Modules.Analytics.Core;
using SeekAndSort.Runtime.Ads;

namespace SeekAndSort.Runtime.Analytics.Events.Ads
{
	[UsedImplicitly]
	public class InterstitialAdRequestedAnalyticsEvent : AnalyticsEvent
	{
		public InterstitialAdRequestedAnalyticsEvent (AnalyticsDispatcher dispatcher) : base(dispatcher) {}

		public void Dispatch (AdPlacement placement, InterstitialAdType adType)
		{
			const string eventId = "inter_request";

			Dictionary<string, object> parameters = new() {
				["placement"] = placement.ToString(),
				["type"]      = adType.ToString()
			};

			this.DispatchToAppMetrica(eventId, parameters);
		}
	}
}
