using System;
using JetBrains.Annotations;
using Modules.Ads.Abstractions;
using UnityEngine;

// ReSharper disable AccessToStaticMemberViaDerivedType
namespace Modules.Ads.Applovin.Todo
{
	// TODO Refactor: this
	[UsedImplicitly]
	internal class BannerAd : AdBase, IBannerAd
	{
		private readonly BannerAdSettings _settings;
		private readonly ServiceSettings  _serviceSettings;

		public event Action<AdRevenueInfo> RevenuePaid;

		private bool _isInitialized;

		public BannerAd (ServiceSettings serviceSettings, BannerAdSettings settings)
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
				Debug.LogWarning("Banner ad is already initialized");
				return;
			}

			MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += HandleAdRevenuePaid;

			_isInitialized = true;

			Load();
		}

		protected override void LoadInternal ()
		{
			MaxSdk.CreateBanner(_settings.UnitId, _settings.Position);
		}

		public void Show ()
		{
			MaxSdk.ShowBanner(_settings.UnitId);
		}

		public void Hide ()
		{
			MaxSdk.HideBanner(_settings.UnitId);
		}

		public Rect GetRect()
		{
			Rect originRect = MaxSdk.GetBannerLayout(_settings.UnitId);
			float density    = MaxSdkUtils.GetScreenDensity();
			return new Rect(originRect.position * density, originRect.size * density);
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
			MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent -= HandleAdRevenuePaid;
		}
	}
}
