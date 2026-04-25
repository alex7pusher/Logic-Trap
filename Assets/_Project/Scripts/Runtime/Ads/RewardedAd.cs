using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Ads.Abstractions;
using Modules.InputHandler;
using Modules.UISystem;
using SeekAndSort.Runtime.Ads;
using SeekAndSort.Runtime.Analytics.Events.Ads;


namespace PieceOfArt.Runtime.Ads
{
	[UsedImplicitly]
	public class RewardedAd
	{
		private readonly IRewardedAd                       _rewardedAd;
		private readonly IInputHandler                     _inputHandler;
		private readonly RewardedAdRequestedAnalyticsEvent _requestedAnalyticsEvent;
		private readonly RewardedAdReadyAnalyticsEvent     _readyAnalyticsEvent;
		private readonly RewardedAdShownAnalyticsEvent     _shownAnalyticsEvent;
		private readonly AdsLogger                         _logger;
		private readonly IUISystem                         _uiSystem;
		
		public bool IsReady => _rewardedAd.IsReady;

		public event Action OnLoaded;

		public RewardedAd (
			IRewardedAd rewardedAd,
			IInputHandler inputHandler,
			RewardedAdRequestedAnalyticsEvent requestedAnalyticsEvent,
			RewardedAdReadyAnalyticsEvent readyAnalyticsEvent,
			RewardedAdShownAnalyticsEvent shownAnalyticsEvent,
			AdsLogger logger,
			IUISystem uiSystem
		)
		{
			_rewardedAd              = rewardedAd;
			_inputHandler            = inputHandler;
			_requestedAnalyticsEvent = requestedAnalyticsEvent;
			_readyAnalyticsEvent     = readyAnalyticsEvent;
			_shownAnalyticsEvent     = shownAnalyticsEvent;
			_logger                  = logger;
			_uiSystem                = uiSystem;
		}
		
		public void Initialize ()
		{
			_rewardedAd.OnLoaded += () => OnLoaded?.Invoke();
		}

		public async UniTask<bool> TryShow (
			AdPlacement placement,
			AdRewardType rewardType,
			float? preDelay = null,
			CancellationToken cancellationToken = default
		)
		{
			_requestedAnalyticsEvent.Dispatch(placement, rewardType);

			if (!IsReady)
			{
				_logger.LogWarning($"Rewarded ad is not ready for placement: {placement}");

				HandleNoFill();

				return false;
			}

			_readyAnalyticsEvent.Dispatch();

			if (preDelay is > 0)
			{
				using (_inputHandler.InputSuspended())
				{
					await UniTask.Delay(TimeSpan.FromSeconds(preDelay.Value), cancellationToken: cancellationToken);
				}
			}

			bool isShown = await _rewardedAd.ShowAsync(placement, cancellationToken);

			if (isShown)
			{
				_shownAnalyticsEvent.Dispatch(placement, rewardType);
			}

			return isShown;
		}

		// TODO: Implement proper no fill handling
		private void HandleNoFill ()
		{
			// _uiSystem.SpawnDialog<InternetConnectionFailedDialog>().Forget();
		}
	}
}
