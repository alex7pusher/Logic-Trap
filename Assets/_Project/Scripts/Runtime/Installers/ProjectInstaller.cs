using Modules.AppCore.Zenject;
using Modules.ApplicationStatusMonitor.Zenject;
using Modules.BackButtonService;
using Modules.Mediator.Zenject;
using Modules.StateMachine.Zenject;
using SeekAndSort.Runtime.AppCore;
using SeekAndSort.Runtime.Bootstrap;
using SeekAndSort.Runtime.PersistentData;
using SeekAndSort.Runtime.Preferences;
using SeekAndSort.Runtime.SettingsMenu;
using SeekAndSort.Runtime.UI;
using Zenject;

namespace SeekAndSort.Runtime.Installers
{
	public class ProjectInstaller : MonoInstaller
	{
		public override void InstallBindings ()
		{
			Container.BindMediator(this);

			Container.BindInterfacesTo<AppStatesSetup>()
			         .AsSingle();
            
			AnalyticsInstaller.Install(Container);
			AppCoreInstaller.Install(Container);
			AppStatusMonitorInstaller.Install(Container);
			BackButtonServiceInstaller.Install(Container);
			BootstrapInstaller.Install(Container);
			PersistentDataInstaller.Install(Container);
			StateMachineInstaller.Install(Container);
			UiInstaller.Install(Container);
			SettingsMenuInstaller.Install(Container);
			PreferencesServiceInstaller.Install(Container);
			GameplayInstaller.Install(Container);

			// // TODO Refactor: remove
			// Container.BindFactory<GameplayController, GameplayController.Factory>()
			//          .FromSubContainerResolve()
			//          .ByInstaller<GameplayInstaller>()
			//          .AsSingle()
			//          .NonLazy();
		}
	}
}