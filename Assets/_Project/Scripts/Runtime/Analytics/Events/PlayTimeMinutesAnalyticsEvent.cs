using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Analytics.AppMetrica;
using Modules.Analytics.Core;

namespace SeekAndSort.Runtime.Analytics.Events
{
    [UsedImplicitly]
    public class PlayTimeMinutesAnalyticsEvent : AnalyticsEvent
    {
        public PlayTimeMinutesAnalyticsEvent (AnalyticsDispatcher dispatcher) : base(dispatcher) {}

        public void Dispatch (long minutes)
        {
            const string eventId = "play_time_minutes";

            Dictionary<string, object> parameters = new() {
                ["minutes"] = minutes
            };

            this.DispatchToAppMetrica(eventId, parameters);
        }
    }
}