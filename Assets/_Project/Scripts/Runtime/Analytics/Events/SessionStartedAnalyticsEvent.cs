using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Analytics.AppMetrica;
using Modules.Analytics.Core;
using SeekAndSort.Runtime.PersistentData;

namespace SeekAndSort.Runtime.Analytics.Events
{
    [UsedImplicitly]
    public class SessionStartedAnalyticsEvent : AnalyticsEvent
    {
        private readonly UserData _userData;

        public SessionStartedAnalyticsEvent (AnalyticsDispatcher dispatcher, UserData userData) : base(dispatcher)
        {
            _userData = userData;
        }

        public void Dispatch ()
        {
            const string eventId = "session_started";

            Dictionary<string, object> parameters = new() {
                ["count"] = _userData.SessionCount
            };

            this.DispatchToAppMetrica(eventId, parameters);
        }
    }
}