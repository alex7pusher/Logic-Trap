using JetBrains.Annotations;
using SeekAndSort.Runtime.UI.Hints;
using SeekAndSort.Runtime.UI.Lobby;
using SeekAndSort.Runtime.UI.Pause;
using Zenject;

namespace SeekAndSort.Runtime.UI
{
	[UsedImplicitly]
	public class UiInstaller : Installer<UiInstaller>
	{
		public override void InstallBindings()
		{
			Container.BindIFactory<LoadingScreenController>().AsSingle();
			
			Container.BindIFactory<LobbyScreenFacade>().AsSingle();
			Container.Bind<LobbyScreenPresenter>().AsSingle();
			
			Container.BindIFactory<PauseDialogController>().AsSingle();

			Container.BindIFactory<WinScreenFacade>().AsSingle();
			Container.Bind<WinScreenPresenter>().AsSingle();

			Container.Bind<HintScreenFacade>().AsSingle();
			Container.Bind<HintScreenPresenter>().AsSingle();
		}
	}
}