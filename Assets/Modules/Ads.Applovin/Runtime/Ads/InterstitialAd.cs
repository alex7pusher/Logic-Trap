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
	internal class InterstitialAd : AdBase, IInterstitialAd
	{
		private readonly ServiceSettings _serviceSettings;
		private readonly AdSettings      _adSettings;

		private bool _isInitialized;

		private UniTaskCompletionSource _showCompletionSource;

		public bool IsReady => MaxSdk.IsInterstitialReady(_adSettings.UnitId);

		public DateTime? LastSuccessfulShowTime {get; private set;}

		public event Action<AdRevenueInfo> RevenuePaid;

		internal InterstitialAd (ServiceSettings serviceSettings, AdSettings adSettings)
		{
			_serviceSettings = serviceSettings;
			_adSettings      = adSettings;
		}

		public override void Initialize ()
		{
			#if UNITY_EDITOR
			if (_serviceSettings.SuspendAdsInEditor) return;
			#endif
			if (_isInitialized)
			{
				Debug.LogWarning("Interstitial ad is already initialized");
				return;
			}

			MaxSdkCallbacks.Interstitial.OnAdLoadedEvent        += HandleAdLoaded;
			MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent    += HandleAdLoadFailed;
			MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent     += HandleAdDisplayed;
			MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += HandleAdDisplayFailed;
			MaxSdkCallbacks.Interstitial.OnAdHiddenEvent        += HandleAdHiddenEvent;
			MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent   += HandleAdRevenuePaid;

			_isInitialized = true;

			Load();
		}

		protected override void LoadInternal ()
		{
			MaxSdk.LoadInterstitial(_adSettings.UnitId);
		}

		public async UniTask ShowAsync (string placement, CancellationToken cancellationToken)
		{
			#if UNITY_EDITOR
			if (_serviceSettings.SuspendAdsInEditor) return;
			#endif
			if (!IsReady)
			{
				Debug.LogWarning($"Interstitial ad is not ready for placement: {placement}");
				return;
			}

			_showCompletionSource ??= new UniTaskCompletionSource();

			CancellationTokenRegistration registration = cancellationToken.Register(() => _showCompletionSource.TrySetResult());

			try
			{
				MaxSdk.ShowInterstitial(_adSettings.UnitId, placement);
				await _showCompletionSource.Task;
			} finally
			{
				await registration.DisposeAsync();
			}

			_showCompletionSource = null;
		}

		private void HandleAdLoaded (string unitId, MaxSdkBase.AdInfo adInfo)
		{
			Debug.Log("Interstitial Ad Loaded");
		}

		private void HandleAdLoadFailed (string unitId, MaxSdkBase.ErrorInfo errorInfo)
		{
			Debug.LogError($"Interstitial Ad Load Failed: {errorInfo.Message}");
			RetryLoad();
		}

		private void HandleAdDisplayed (string unitId, MaxSdkBase.AdInfo adInfo)
		{
			Debug.Log("Interstitial Ad Displayed");
		}

		private void HandleAdDisplayFailed (string unitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
		{
			_showCompletionSource.TrySetResult();
			Debug.LogError($"Interstitial Ad Display Failed: {errorInfo.Message}");
			Load();
		}

		private void HandleAdHiddenEvent (string unitId, MaxSdkBase.AdInfo adInfo)
		{
			LastSuccessfulShowTime = DateTime.Now;

			_showCompletionSource.TrySetResult();
			Debug.Log("Interstitial Ad Hidden");
			Load();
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
				MaxSdkCallbacks.Interstitial.OnAdLoadedEvent        -= HandleAdLoaded;
				MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent    -= HandleAdLoadFailed;
				MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent     -= HandleAdDisplayed;
				MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent -= HandleAdDisplayFailed;
				MaxSdkCallbacks.Interstitial.OnAdHiddenEvent        -= HandleAdHiddenEvent;
				MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent   -= HandleAdRevenuePaid;

				_isInitialized = false;
			}
		}
	}
}
