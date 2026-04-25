using Modules.UISystem;
using UnityEngine;
using UnityEngine.UI;

namespace SeekAndSort.Runtime.UI.Pause
{
    [AddressableAutoKey("Pause Dialog")]
    public class PauseDialog : UIDialog
    {
        [SerializeField] private Button _lobbyButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _closeButton;
        
        public Button.ButtonClickedEvent LobbyButtonClicked => _lobbyButton.onClick;
        public Button.ButtonClickedEvent RestartButtonClicked => _restartButton.onClick;
        public Button.ButtonClickedEvent CloseButtonClicked => _closeButton.onClick;
    }
}
