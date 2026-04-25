using JetBrains.Annotations;
using SeekAndSort.Runtime.Analytics.Events;
using SeekAndSort.Runtime.PersistentData;
using UnityEngine;
using Zenject;

namespace SeekAndSort.Runtime.Analytics.Dispatchers
{
    [UsedImplicitly]
    public class PlayTimeAnalyticsDispatcher : ITickable
    {
        private const int MaxSeconds = 300;

        private readonly UserData _userData;

        private readonly PlayTimeSecondsAnalyticsEvent _secondsEvent;
        private readonly PlayTimeMinutesAnalyticsEvent _minutesEvent;

        private bool  _isStarted;
        private float _timeTracker;
        private long  _lastDispatchedMinute;

        public PlayTimeAnalyticsDispatcher (
            UserData userData,
            PlayTimeMinutesAnalyticsEvent minutesEvent,
            PlayTimeSecondsAnalyticsEvent secondsEvent
            )
        {
            _secondsEvent = secondsEvent;
            _minutesEvent = minutesEvent;
            _userData     = userData;
        }

        public void Start ()
        {
            _lastDispatchedMinute = _userData.PlayTimeMinutes;
            _isStarted            = true;
        }

        public void Tick ()
        {
            if (_isStarted == false)
            {
                return;
            }

            _timeTracker += Time.deltaTime;

            int seconds = (int)_timeTracker;

            if (seconds < 1)
            {
                return;
            }

            _userData.IncreasePlayTime(seconds);
            _timeTracker -= seconds;

            if (_userData.PlayTimeSeconds <= MaxSeconds)
            {
                _secondsEvent.Dispatch(_userData.PlayTimeSeconds);
            }

            if (_userData.PlayTimeMinutes > _lastDispatchedMinute)
            {
                _minutesEvent.Dispatch(_userData.PlayTimeMinutes);

                _lastDispatchedMinute = _userData.PlayTimeMinutes;
            }
        }
    }
}