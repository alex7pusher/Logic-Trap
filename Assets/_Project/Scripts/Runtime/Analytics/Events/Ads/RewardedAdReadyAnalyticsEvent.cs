using JetBrains.Annotations;
using Modules.Analytics.AppMetrica;
using Modules.Analytics.Core;

namespace SeekAndSort.Runtime.Analytics.Events.Ads
{
	[UsedImplicitly]
	public class RewardedAdReadyAnalyticsEvent : AnalyticsEvent
	{
		public RewardedAdReadyAnalyticsEvent (AnalyticsDispatcher dispatcher) : base(dispatcher) {}

		public void Dispatch ()
		{
			const string eventId = "rewarded_ready";

			this.DispatchToAppMetrica(eventId);
		}
	}
}
