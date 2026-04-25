using JetBrains.Annotations;
using Modules.Analytics.AppMetrica.Zenject;
using SeekAndSort.Runtime.Analytics.Dispatchers;
using SeekAndSort.Runtime.Analytics.Events;
using SeekAndSort.Runtime.Analytics.Events.Ads;
using Zenject;

namespace SeekAndSort.Runtime.Installers
{
	[UsedImplicitly]
	public class AnalyticsInstaller : Installer<AnalyticsInstaller>
	{
		public override void InstallBindings ()
		{
			BindAdapters();
			BindEvents();
			BindAdEvents();
			BindDispatchers();
		}
        
		private void BindAdapters ()
		{
			AppMetricaAdapterInstaller.Install(Container);
		}
        
		private void BindEvents ()
		{
			Container.Bind<PlayTimeSecondsAnalyticsEvent>().AsSingle();
			Container.Bind<PlayTimeMinutesAnalyticsEvent>().AsSingle();
			
			Container.Bind<SegmentationAnalyticsEvent>().AsSingle();
			
			Container.Bind<LevelCompletedAnalyticsEvent>().AsSingle();
			Container.Bind<LevelStartedAnalyticsEvent>().AsSingle();
			Container.Bind<SessionStartedAnalyticsEvent>().AsSingle();
		}

		private void BindAdEvents()
		{
			Container.Bind<InterstitialAdRequestedAnalyticsEvent>().AsSingle();
			Container.Bind<InterstitialAdReadyAnalyticsEvent>().AsSingle();
			Container.Bind<InterstitialAdShownAnalyticsEvent>().AsSingle();
			
			Container.Bind<RewardedAdRequestedAnalyticsEvent>().AsSingle();
			Container.Bind<RewardedAdReadyAnalyticsEvent>().AsSingle();
			Container.Bind<RewardedAdShownAnalyticsEvent>().AsSingle();
			
			Container.Bind<AdRevenuePaidAnalyticsEvent>().AsSingle();
		}

		private void BindDispatchers ()
		{
			Container.BindInterfacesAndSelfTo<PlayTimeAnalyticsDispatcher>().AsSingle();
			Container.BindInterfacesTo<AdRevenueDispatcher>().AsSingle().NonLazy();
		}
	}
}