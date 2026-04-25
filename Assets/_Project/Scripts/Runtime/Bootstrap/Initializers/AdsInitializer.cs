using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Ads.Abstractions;
using Modules.Bootstrap.Interfaces;
using PieceOfArt.Runtime.Ads;
using SeekAndSort.Runtime.Ads;

namespace SeekAndSort.Runtime.Bootstrap.Initializers
{
	[UsedImplicitly]
	public class AdsInitializer : IBootstrapInitializer
	{
		private readonly IInterstitialAd _interstitialAd;
		private readonly IBannerAd       _bannerAd;
		private readonly IRewardedAd _rewardedAd;
		private readonly RewardedAd _rewardedAdImpl;

		private readonly BannerAd _bannerAdAdapter;

		public AdsInitializer (
			IInterstitialAd interstitialAd,
			IBannerAd       bannerAd,
			IRewardedAd	   rewardedAd,
			RewardedAd rewardedAdImpl,
			BannerAd        bannerAdAdapter
		)
		{
			_interstitialAd  = interstitialAd;
			_bannerAd        = bannerAd;
			_rewardedAd = rewardedAd;
			_rewardedAdImpl = rewardedAdImpl;
			_bannerAdAdapter = bannerAdAdapter;
		}

		public UniTask Initialize (CancellationToken cancellationToken = default)
		{
			_interstitialAd.Initialize();
			_bannerAd.Initialize();
			_rewardedAd.Initialize();
			
			_rewardedAdImpl.Initialize();

			return UniTask.CompletedTask;
		}
	}
}