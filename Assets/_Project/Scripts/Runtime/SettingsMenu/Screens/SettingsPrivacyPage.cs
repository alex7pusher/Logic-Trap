using Modules.UISystem;
using UnityEngine;
using UnityEngine.UI;

namespace SeekAndSort.Runtime.SettingsMenu.Screens
{
	[AddressableAutoKey("Settings Privacy Page")]
	public class SettingsPrivacyPage : UIScreen
	{
		[Space]
		[SerializeField] private Button _backButton;

		[Space]
		[SerializeField] private Button _deleteMyDataButton;
		[SerializeField] private Button _privacyPolicyButton;

		public Button.ButtonClickedEvent BackButtonClicked          => _backButton.onClick;
		public Button.ButtonClickedEvent DeleteMyDataButtonClicked  => _deleteMyDataButton.onClick;
		public Button.ButtonClickedEvent PrivacyPolicyButtonClicked => _privacyPolicyButton.onClick;
	}
}
