using PieceOfArt.Runtime.Ads;
using SeekAndSort.Runtime.Ads;
using SeekAndSort.Runtime.Ads.Settings;
using SeekAndSort.Runtime.Bootstrap.Initializers;
using SeekAndSort.Runtime.Utilities;
using UnityEngine;
using Zenject;

namespace SeekAndSort.Runtime.Installers
{
	[CreateAssetMenu(fileName = "Ads Installer", menuName = ProjectUtils.InstallerPath + "Ads Installer")]
	public class AdsInstaller : ScriptableObjectInstaller
	{
		[SerializeField] private AdsCommonSettings _settings;

		public override void InstallBindings ()
		{
			Container.BindInterfacesAndSelfTo<AdsInitializer>()
			         .AsSingle();

			Container.BindInstance(_settings)
			         .AsSingle();

			Container.Bind<AdsLogger>()
			         .AsSingle();

			Container.Bind<GenericInterstitialAd>()
			         .AsSingle();
			
			Container.Bind<RewardedAd>()
			         .AsSingle();

			Container.Bind<BannerAd>()
			         .AsSingle();
		}
	}
}