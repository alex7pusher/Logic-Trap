using System;
using System.Globalization;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Ads.Abstractions;
using Modules.InputHandler;
using SeekAndSort.Runtime.Ads.Settings;
using SeekAndSort.Runtime.Analytics.Events.Ads;
using SeekAndSort.Runtime.PersistentData;

namespace SeekAndSort.Runtime.Ads
{
	[UsedImplicitly]
	public class GenericInterstitialAd
	{
		private readonly IInterstitialAd                       _ad;
		[UsedImplicitly] private readonly IInputHandler        _inputHandler;
		private readonly InterstitialAdsSettings               _settings;
		private readonly UserData                              _userData;
		private readonly InterstitialAdRequestedAnalyticsEvent _requestedAnalyticsEvent;
		private readonly InterstitialAdReadyAnalyticsEvent     _readyAnalyticsEvent;
		private readonly InterstitialAdShownAnalyticsEvent     _shownAnalyticsEvent;
		private readonly AdsLogger                             _logger;

		public GenericInterstitialAd (
			IInterstitialAd ad,
			IInputHandler inputHandler,
			InterstitialAdsSettings settings,
			UserData userData,
			InterstitialAdRequestedAnalyticsEvent requestedAnalyticsEvent,
			InterstitialAdReadyAnalyticsEvent readyAnalyticsEvent,
			InterstitialAdShownAnalyticsEvent shownAnalyticsEvent,
			AdsLogger logger
		)
		{
			_ad                      = ad;
			_inputHandler            = inputHandler;
			_settings                = settings;
			_userData                = userData;
			_requestedAnalyticsEvent = requestedAnalyticsEvent;
			_readyAnalyticsEvent     = readyAnalyticsEvent;
			_shownAnalyticsEvent     = shownAnalyticsEvent;
			_logger                  = logger;
		}

		public async UniTask<bool> TryShow (AdPlacement placement, float? preDelay = null, CancellationToken cancellationToken = default)
		{
			if (!_settings.FeatureEnabled)
			{
				_logger.Log("Interstitial ads disabled");
				return false;
			}

			// TODO Refactor: why FinishedLevelsCount is used here instead of an index?
			if (_userData.CurrentLevelIndex < _settings.StartAfterLevels)
			{
				_logger.Log(string.Format(
					"Interstitial ads level count is not reached. {0}/{1}",
					_userData.CurrentLevelIndex.ToString(),
					_settings.StartAfterLevels.ToString())
				);

				return false;
			}

			TimeSpan timeDelta = GetTimeDelta();

			if (_settings.Timeout > timeDelta.TotalSeconds)
			{
				string currentTime = timeDelta.TotalSeconds.ToString("F1", CultureInfo.InvariantCulture);
				string timeout     = _settings.Timeout.ToString("F1", CultureInfo.InvariantCulture);
				_logger.Log($"Interstitial ad timeout is not reached. {currentTime}/{timeout}");
				return false;
			}

			_requestedAnalyticsEvent.Dispatch(placement, InterstitialAdType.Regular);

			if (!_ad.IsReady)
			{
				_logger.LogWarning($"Interstitial ad is not ready for placement: {placement}");
				return false;
			}

			_readyAnalyticsEvent.Dispatch();

			await Show(placement, preDelay, cancellationToken);

			return true;
		}

		private TimeSpan GetTimeDelta ()
		{
			DateTime showTime  = _ad.LastSuccessfulShowTime ?? DateTime.MinValue;
			TimeSpan timeDelta = DateTime.Now - showTime;

			return timeDelta;
		}

		private async UniTask Show (AdPlacement placement, float? preDelay, CancellationToken cancellationToken)
		{
			#if !UNITY_EDITOR
			_inputHandler.InputSuspended();
			#endif

			try
			{
				if (preDelay is > 0)
				{
					await UniTask.Delay(TimeSpan.FromSeconds(preDelay.Value), cancellationToken: cancellationToken);
				}

				_shownAnalyticsEvent.Dispatch(placement, InterstitialAdType.Regular);
				_userData.IncreaseInterShowCount();

				await _ad.ShowAsync(placement.ToString(), cancellationToken);
			} // ReSharper disable once RedundantEmptyFinallyBlock
			finally
			{
				#if !UNITY_EDITOR
				_inputHandler.ResumeInput();
				#endif
			}
		}
	}
}
