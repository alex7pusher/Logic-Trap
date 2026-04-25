using Modules.UISystem;
using UnityEngine;
using UnityEngine.UI;

namespace SeekAndSort.Runtime.UI
{
	[AddressableAutoKey("Win Screen")]
	public class WinScreen : UIScreen
	{
		[SerializeField] private Button _nextButton;

		public Button.ButtonClickedEvent OnNextButtonClicked => _nextButton.onClick;
	}
}