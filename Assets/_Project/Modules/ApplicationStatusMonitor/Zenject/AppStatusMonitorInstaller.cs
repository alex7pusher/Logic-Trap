using JetBrains.Annotations;
using Zenject;


namespace Modules.ApplicationStatusMonitor.Zenject
{
	[UsedImplicitly]
	public class AppStatusMonitorInstaller : Installer<AppStatusMonitorInstaller>
	{
		public override void InstallBindings ()
		{
			Container.Bind<IAppStatusMonitor>()
			         .To<AppStatusMonitor>()
			         .FromNewComponentOnNewGameObject()
			         .WithGameObjectName("App Status Monitor")
			         .AsSingle()
			         .NonLazy();
		}
	}
}
