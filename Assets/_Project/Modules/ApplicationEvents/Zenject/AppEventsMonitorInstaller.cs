using JetBrains.Annotations;
using Zenject;


namespace Modules.ApplicationEvents.Zenject
{
	[PublicAPI]
	public sealed class AppEventsMonitorInstaller : Installer<AppEventsMonitorInstaller>
	{
		public override void InstallBindings ()
		{
			Container.BindInterfacesTo<AppEventsMonitor>()
			         .FromNewComponentOnNewGameObject()
			         .WithGameObjectName("App Events Monitor")
			         .AsSingle()
			         .NonLazy();
		}
	}
}
