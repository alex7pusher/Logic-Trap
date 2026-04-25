using System.Collections.Generic;
using AdjustSdk;
using JetBrains.Annotations;
using Modules.Analytics.AppMetrica;
using Modules.Analytics.Core;
using SeekAndSort.Runtime.Ads;

namespace SeekAndSort.Runtime.Analytics.Events.Ads
{
	[UsedImplicitly]
	public class InterstitialAdShownAnalyticsEvent : AnalyticsEvent
	{
		public InterstitialAdShownAnalyticsEvent (AnalyticsDispatcher dispatcher) : base(dispatcher) {}

		public void Dispatch (AdPlacement placement, InterstitialAdType adType)
		{
			const string eventId = "inter_show";

			Dictionary<string, object> parameters = new() {
				["placement"] = placement.ToString(),
				["type"]      = adType.ToString()
			};

			this.DispatchToAppMetrica(eventId, parameters);

			// TODO Refactor: to Adapter

			AdjustEvent @event = new("xxf55m");
			Adjust.TrackEvent(@event);
		}
	}
}
