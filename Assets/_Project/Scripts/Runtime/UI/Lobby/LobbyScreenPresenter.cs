using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Mediator;
using SeekAndSort.Runtime.Ads;
using SeekAndSort.Runtime.Mediator.Commands;
using SeekAndSort.Runtime.PersistentData;
using SeekAndSort.Runtime.SettingsMenu;

namespace SeekAndSort.Runtime.UI.Lobby
{
	[UsedImplicitly]
	public class LobbyScreenPresenter
	{
		private readonly UserData  _userData;
		private readonly IMediator _mediator;
		private readonly GenericInterstitialAd _interstitialAd;
		private readonly SettingsMenuController _settingsMenu;

		private LobbyScreen _screen;

		public LobbyScreenPresenter(UserData               userData,
		                            IMediator              mediator,
		                            GenericInterstitialAd  interstitialAd,
		                            SettingsMenuController settingsMenu)
		{
			_userData = userData;
			_mediator = mediator;
			_interstitialAd = interstitialAd;
			_settingsMenu = settingsMenu;
		}

		public LobbyScreenPresenter WithScreen(LobbyScreen screen)
		{
			_screen = screen;
			
			_screen.SettingsButtonClicked.AddListener(HandleSettingsButtonClicked);
			_screen.OnPlayButtonClick.AddListener(HandlePlayClicked);
			
			_screen.LobbyLevelChanger.OnApplied += HandleLevelChange;

			return this;
		}

		private void HandlePlayClicked()
		{
			Impl().Forget();
			return;
			
			async UniTaskVoid Impl()
			{
				_screen.SetInteractable(false);
			
				await _interstitialAd.TryShow(AdPlacement.MainScreen, 0.25f);

				_mediator.SendAsync(new PlayLevelCommand()).Forget();
			}
		}
		
		private void HandleSettingsButtonClicked ()
		{
			_settingsMenu.ShowAsync().Forget();
		}

		private void HandleLevelChange(int levelIndex)
		{
			_userData.SetLevelIndex(levelIndex);

			_mediator.SendAsync(new ReloadLobbyCommand());
		}

		public async ValueTask DisposeAsync()
		{
			_screen.SettingsButtonClicked.RemoveAllListeners();
			_screen.OnPlayButtonClick.RemoveAllListeners();
			_screen.LobbyLevelChanger.OnApplied -= HandleLevelChange;

			await _screen.FadeOutAndDestroy();
		}
	}
}