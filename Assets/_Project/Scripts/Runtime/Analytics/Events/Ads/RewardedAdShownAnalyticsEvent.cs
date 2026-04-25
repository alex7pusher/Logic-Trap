using System.Collections.Generic;
using AdjustSdk;
using JetBrains.Annotations;
using Modules.Analytics.AppMetrica;
using Modules.Analytics.Core;
using SeekAndSort.Runtime.Ads;

namespace SeekAndSort.Runtime.Analytics.Events.Ads
{
	[UsedImplicitly]
	public class RewardedAdShownAnalyticsEvent : AnalyticsEvent
	{
		public RewardedAdShownAnalyticsEvent (AnalyticsDispatcher dispatcher) : base(dispatcher) {}

		public void Dispatch (AdPlacement placement, string reward)
		{
			const string eventId = "rewarded_show";

			Dictionary<string, object> parameters = new() {
				["placement"] = placement.ToString(),
				["reward"]    = reward
			};

			this.DispatchToAppMetrica(eventId, parameters);

			// TODO Refactor: to Adapter

			AdjustEvent @event = new AdjustEvent("9531wn");
			Adjust.TrackEvent(@event);
		}
	}
}
