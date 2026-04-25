using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Analytics.AppMetrica;
using Modules.Analytics.Core;
using SeekAndSort.Runtime.Ads;

namespace SeekAndSort.Runtime.Analytics.Events.Ads
{
	[UsedImplicitly]
	public class RewardedAdRequestedAnalyticsEvent : AnalyticsEvent
	{
		public RewardedAdRequestedAnalyticsEvent (AnalyticsDispatcher dispatcher) : base(dispatcher) {}

		public void Dispatch (AdPlacement placement, string reward)
		{
			const string eventId = "rewarded_request";

			Dictionary<string, object> readOnlyDictionary = new() {
				["placement"] = placement.ToString(),
				["reward"]    = reward
			};

			this.DispatchToAppMetrica(eventId, readOnlyDictionary);
		}
	}
}
