using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Analytics.AppMetrica;
using Modules.Analytics.Core;

namespace SeekAndSort.Runtime.Analytics.Events
{
	[UsedImplicitly]
	public class SegmentationAnalyticsEvent : AnalyticsEvent
	{
		public SegmentationAnalyticsEvent (AnalyticsDispatcher dispatcher) : base(dispatcher) {}

		public void Dispatch (string testId, string message)
		{
			const string eventId = "ab_test";

			Dictionary<string, object> parameters = new() {
				[testId] = message
			};

			this.DispatchToAppMetrica(eventId, parameters);
		}
	}
}