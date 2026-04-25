// ReSharper disable AccessToStaticMemberViaDerivedType

using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Ads.Abstractions;
using UnityEngine;


namespace Modules.Ads.Applovin
{
	[UsedImplicitly]
	internal class RewardedAd : AdBase, IRewardedAd
	{
		private readonly ServiceSettings _serviceSettings;
		private readonly AdSettings      _settings;

		private bool _isInitialized;
		private bool _rewardReceived;

		private UniTaskCompletionSource _showCompletionSource;

		public bool IsReady => MaxSdk.IsRewardedAdReady(_settings.UnitId);

		public event Action<AdRevenueInfo> RevenuePaid;
		public event Action OnLoaded;

		public RewardedAd (ServiceSettings serviceSettings, AdSettings settings)
		{
			_serviceSettings = serviceSettings;
			_settings        = settings;
		}

		public override void Initialize ()
		{
			#if UNITY_EDITOR
			if (_serviceSettings.SuspendAdsInEditor) return;
			#endif
			if (_isInitialized)
			{
				Debug.LogWarning("Rewarded ad is already initialized");
				return;
			}

			MaxSdkCallbacks.Rewarded.OnAdLoadedEvent         += HandleAdLoaded;
			MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent     += HandleAdLoadFailed;
			MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent      += HandleAdDisplayed;
			MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent  += HandleAdDisplayFailed;
			MaxSdkCallbacks.Rewarded.OnAdHiddenEvent         += HandleAdHidden;
			MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += HandleAdReceivedReward;
			MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent    += HandleAdRevenuePaid;

			_isInitialized = true;

			Load();
		}

		protected override void LoadInternal ()
		{
			MaxSdk.LoadRewardedAd(_settings.UnitId);
		}

		public async UniTask<bool> ShowAsync (string placement, CancellationToken cancellationToken)
		{
			#if UNITY_EDITOR
			if (_serviceSettings.SuspendAdsInEditor) return true;
			#endif
			if (IsReady == false)
			{
				Debug.LogWarning($"Rewarded ad is not ready for placement: {placement}");
				return false;
			}

			_showCompletionSource ??= new UniTaskCompletionSource();

			CancellationTokenRegistration registration = cancellationToken.Register(() => _showCompletionSource.TrySetResult());

			_rewardReceived = false;

			bool result;

			try
			{
				MaxSdk.ShowRewardedAd(_settings.UnitId, placement);
				await _showCompletionSource.Task;
				result = _rewardReceived;
			} finally
			{
				_rewardReceived = false;
				await registration.DisposeAsync();
			}

			_showCompletionSource = null;

			return result;
		}

		private void HandleAdLoaded (string unitId, MaxSdkBase.AdInfo adInfo)
		{
			OnLoaded?.Invoke();
			Debug.Log("Rewarded Ad Loaded");
		}

		private void HandleAdLoadFailed (string unitId, MaxSdkBase.ErrorInfo errorInfo)
		{
			Debug.LogError($"Rewarded Ad Load Failed: {errorInfo.Message}");
			RetryLoad();
		}

		private void HandleAdDisplayed (string unitId, MaxSdkBase.AdInfo adInfo)
		{
			Debug.Log("Rewarded Ad Displayed");
		}

		private void HandleAdDisplayFailed (string unitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
		{
			_showCompletionSource.TrySetResult();
			Debug.LogError($"Rewarded Ad Display Failed: {errorInfo.Message}");
			Load();
		}

		private void HandleAdHidden (string arg1, MaxSdkBase.AdInfo arg2)
		{
			_showCompletionSource.TrySetResult();
			Debug.Log("Rewarded Ad Hidden");
			Load();
		}

		private void HandleAdReceivedReward (string unitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo adInfo)
		{
			_rewardReceived = true;
		}

		private void HandleAdRevenuePaid (string unitId, MaxSdkBase.AdInfo adInfo)
		{
			const string currency = "USD";

			AdRevenueInfo revenueInfo = new(
				adInfo.Revenue,
				currency,
				adInfo.AdFormat,
				adInfo.NetworkName,
				adInfo.NetworkPlacement,
				adInfo.Placement,
				adInfo.CreativeIdentifier,
				adInfo.AdUnitIdentifier
			);

			RevenuePaid?.Invoke(revenueInfo);
		}

		public override void Dispose ()
		{
			_showCompletionSource?.TrySetResult();

			if (_isInitialized)
			{
				MaxSdkCallbacks.Rewarded.OnAdLoadedEvent         -= HandleAdLoaded;
				MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent     -= HandleAdLoadFailed;
				MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent      -= HandleAdDisplayed;
				MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent  -= HandleAdDisplayFailed;
				MaxSdkCallbacks.Rewarded.OnAdHiddenEvent         -= HandleAdHidden;
				MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent -= HandleAdReceivedReward;
				MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent    -= HandleAdRevenuePaid;

				_isInitialized = false;
			}
		}
	}
}
