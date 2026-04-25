using UnityEngine;
using UnityEngine.UI;

namespace SeekAndSort.Runtime.Gameplay.UI
{
	public class GameplayUI : MonoBehaviour
	{
		[SerializeField] private Button _backButton;
		[SerializeField] private Button _pauseButton;
		[SerializeField] private HintButton _hintButton;

		public HintButton HintButton => _hintButton;

		public Button.ButtonClickedEvent BackButtonClicked => _backButton.onClick;
		public Button.ButtonClickedEvent PauseButtonClicked => _pauseButton.onClick;
		public Button.ButtonClickedEvent HintButtonClicked => _hintButton.OnClick;
	}
}