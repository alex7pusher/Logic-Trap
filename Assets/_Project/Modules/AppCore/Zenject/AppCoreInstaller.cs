using JetBrains.Annotations;
using Zenject;


namespace Modules.AppCore.Zenject
{
	[UsedImplicitly]
	public sealed class AppCoreInstaller : Installer<AppCoreInstaller>
	{
		public override void InstallBindings ()
		{
			Container.Bind<AppStateController>()
			         .AsSingle();

			Container.BindInterfacesTo<AppStateControllerZenjectProxy>()
			         .AsSingle();
		}
	}
}
