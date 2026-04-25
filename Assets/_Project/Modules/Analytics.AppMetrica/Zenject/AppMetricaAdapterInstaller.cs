using JetBrains.Annotations;
using Modules.Analytics.Core.Interfaces;
using Zenject;


namespace Modules.Analytics.AppMetrica.Zenject
{
	[PublicAPI]
	public sealed class AppMetricaAdapterInstaller : Installer<AppMetricaAdapterInstaller>
	{
		public override void InstallBindings ()
		{
			Container.Bind<IAnalyticsAdapter>()
			         .To<AppMetricaAdapter>()
			         .AsSingle();
		}
	}
}
