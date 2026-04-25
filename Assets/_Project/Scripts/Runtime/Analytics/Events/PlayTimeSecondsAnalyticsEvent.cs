using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Analytics.AppMetrica;
using Modules.Analytics.Core;

namespace SeekAndSort.Runtime.Analytics.Events
{
    [UsedImplicitly]
    public class PlayTimeSecondsAnalyticsEvent : AnalyticsEvent
    {
        public PlayTimeSecondsAnalyticsEvent (AnalyticsDispatcher dispatcher) : base(dispatcher) {}

        public void Dispatch (long seconds)
        {
            const string eventId = "play_time_seconds";

            Dictionary<string, object> parameters = new() {
                ["seconds"] = seconds
            };

            this.DispatchToAppMetrica(eventId, parameters);
        }
    }
}