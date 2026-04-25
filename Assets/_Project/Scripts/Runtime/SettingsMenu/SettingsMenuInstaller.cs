using JetBrains.Annotations;
using SeekAndSort.Runtime.SettingsMenu.Presenters;
using Zenject;

namespace SeekAndSort.Runtime.SettingsMenu
{
	[UsedImplicitly]
	public class SettingsMenuInstaller : Installer<SettingsMenuInstaller>
	{
		public override void InstallBindings ()
		{
			Container.Bind<SettingsMenuController>()
			         .AsSingle();

			Container.BindIFactory<SettingsMainPagePresenter>()
			         .AsSingle();

			Container.BindIFactory<SettingsPrivacyPagePresenter>()
			         .AsSingle();
		}
	}
}
