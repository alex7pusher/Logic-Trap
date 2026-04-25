using Modules.UISystem;
using SeekAndSort.Runtime.SettingsMenu.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace SeekAndSort.Runtime.SettingsMenu.Screens
{
	[AddressableAutoKey("Settings Main Page")]
	public class SettingsMainPage : UIScreen
	{
		[Space]
		[SerializeField] private Button _backButton;

		[Space]
		[SerializeField] private Button _termsOfUseButton;
		[SerializeField] private Button      _privacySettingsButton;
		[SerializeField] private SoundToggle _soundToggle;

		public Button.ButtonClickedEvent BackButtonClicked                => _backButton.onClick;
		public Button.ButtonClickedEvent TermsOfUseButtonClicked          => _termsOfUseButton.onClick;
		public Button.ButtonClickedEvent PrivacySettingsButtonClicked     => _privacySettingsButton.onClick;
		public Toggle.ToggleEvent        SoundToggled                     => _soundToggle.onValueChanged;

		public void SetSoundToggleState (bool isOn)
		{
			_soundToggle.SetIsOnWithoutNotify(isOn);
		}
	}
}
