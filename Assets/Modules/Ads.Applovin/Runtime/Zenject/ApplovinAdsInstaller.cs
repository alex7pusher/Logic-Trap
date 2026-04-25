using Modules.Ads.Applovin.Todo;
using UnityEngine;
using Zenject;


namespace Modules.Ads.Applovin.Zenject
{
	[CreateAssetMenu(fileName = "Applovin Ads Installer", menuName = "Modules/Ads/Applovin Ads Installer")]
	internal class ApplovinAdsInstaller : ScriptableObjectInstaller
	{
		[SerializeField] private ServiceSettings _serviceSettings;

		[Space]
		[SerializeField] private AdSettings _interstitialSettings;
		[SerializeField] private AdSettings       _rewardedSettings;
		[SerializeField] private BannerAdSettings _bannerSettings;

		public override void InstallBindings ()
		{
			Container.Bind<ServiceSettings>()
			         .FromInstance(_serviceSettings)
			         .AsSingle();

			Container.Bind<MaxSDKInitialization>()
			         .AsSingle();

			Container.BindInterfacesTo<InterstitialAd>()
			         .AsSingle()
			         .WithArguments(_interstitialSettings);

			Container.BindInterfacesTo<RewardedAd>()
			         .AsSingle()
			         .WithArguments(_rewardedSettings);

			Container.BindInterfacesTo<BannerAd>()
			         .AsSingle()
			         .WithArguments(_bannerSettings);
		}
	}
}
