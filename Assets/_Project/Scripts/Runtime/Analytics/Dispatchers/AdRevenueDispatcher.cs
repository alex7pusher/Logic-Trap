using System;
using AdjustSdk;
using Io.AppMetrica;
using JetBrains.Annotations;
using Modules.Ads;
using Modules.Ads.Abstractions;
using SeekAndSort.Runtime.Analytics.Events.Ads;
using UnityEngine;

namespace SeekAndSort.Runtime.Analytics.Dispatchers
{
	[UsedImplicitly]
	public class AdRevenueDispatcher : IDisposable
	{
		private readonly IInterstitialAd             _interstitialAd;
		private readonly IRewardedAd                 _rewardedAd;
		private readonly IBannerAd                   _bannerAd;
		private readonly AdRevenuePaidAnalyticsEvent _adRevenueEvent;

		public AdRevenueDispatcher (
			IInterstitialAd interstitialAd,
			IRewardedAd rewardedAd,
			IBannerAd bannerAd,
			AdRevenuePaidAnalyticsEvent adRevenueEvent
		)
		{
			_interstitialAd = interstitialAd;
			_rewardedAd     = rewardedAd;
			_bannerAd       = bannerAd;
			_adRevenueEvent = adRevenueEvent;

			Debug.Log("AdRevenueDispatcher initialized");
			_interstitialAd.RevenuePaid += HandleAdRevenuePaidInterstitial;
			_rewardedAd.RevenuePaid     += HandleAdRevenuePaidRewarded;
			_bannerAd.RevenuePaid       += HandleAdRevenuePaidBanner;
		}

		private void HandleAdRevenuePaidInterstitial (AdRevenueInfo info)
		{
			HandleAdRevenuePaid(info, "interstitial");
		}

		private void HandleAdRevenuePaidRewarded (AdRevenueInfo info)
		{
			HandleAdRevenuePaid(info, "rewarded");
		}

		private void HandleAdRevenuePaidBanner (AdRevenueInfo info)
		{
			HandleAdRevenuePaid(info, "banner");
		}

		private void HandleAdRevenuePaid (AdRevenueInfo info, string adType)
		{
			DispatchToAdjust(info);
			DispatchToAppMetrica(info, adType);
		}

		private static void DispatchToAdjust (AdRevenueInfo info)
		{
			// ReSharper disable once InconsistentNaming
			const string AdjustAdRevenueSourceAppLovinMAX = "applovin_max_sdk";

			AdjustAdRevenue revenue = new AdjustAdRevenue(AdjustAdRevenueSourceAppLovinMAX);
			revenue.SetRevenue(info.Revenue, info.Currency);
			revenue.AddPartnerParameter("AdFormat",           info.AdFormat);
			revenue.AddPartnerParameter("NetworkName",        info.NetworkName);
			revenue.AddPartnerParameter("NetworkPlacement",   info.NetworkPlacement);
			revenue.AddPartnerParameter("Placement",          info.Placement);
			revenue.AddPartnerParameter("CreativeIdentifier", info.CreativeIdentifier);

			Adjust.TrackAdRevenue(revenue);
		}

		private void DispatchToAppMetrica (AdRevenueInfo info, string adType)
		{
			AdRevenue revenue = new AdRevenue(info.Revenue, info.Currency) {
				AdNetwork       = info.NetworkName,
				AdPlacementName = info.Placement,
				AdPlacementId   = info.CreativeIdentifier,
				AdUnitId        = info.AdUnitId
			};

			AppMetrica.ReportAdRevenue(revenue);

			_adRevenueEvent.Dispatch(adType, info);
		}

		public void Dispose ()
		{
			_interstitialAd.RevenuePaid -= HandleAdRevenuePaidInterstitial;
			_rewardedAd.RevenuePaid     -= HandleAdRevenuePaidRewarded;
			_bannerAd.RevenuePaid       -= HandleAdRevenuePaidBanner;
		}
	}
}
