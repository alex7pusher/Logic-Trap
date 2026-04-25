using JetBrains.Annotations;
using Modules.Analytics.AppMetrica;
using Modules.Analytics.Core;

namespace SeekAndSort.Runtime.Analytics.Events.Ads
{
	[UsedImplicitly]
	public class InterstitialAdReadyAnalyticsEvent : AnalyticsEvent
	{
		public InterstitialAdReadyAnalyticsEvent (AnalyticsDispatcher dispatcher) : base(dispatcher) {}

		public void Dispatch ()
		{
			const string eventId = "inter_ready";

			this.DispatchToAppMetrica(eventId);
		}
	}
}
