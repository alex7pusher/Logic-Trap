using Modules.UISystem;
using UnityEngine;
using UnityEngine.UI;

namespace SeekAndSort.Runtime.UI.Lobby
{
	[AddressableAutoKey("Lobby Screen")]
	public class LobbyScreen : UIScreen
	{
		[SerializeField] private Button   _playButton;
		[SerializeField] private LobbyLevelChanger _lobbyLevelChanger;
		[SerializeField] private Button           _settingsButton;
		
		public LobbyLevelChanger LobbyLevelChanger => _lobbyLevelChanger;

		public Button.ButtonClickedEvent OnPlayButtonClick => _playButton.onClick;
		public Button.ButtonClickedEvent SettingsButtonClicked => _settingsButton.onClick;
	}
}