using Modules.UISystem;
using UnityEngine;
using UnityEngine.UI;

namespace SeekAndSort.Runtime.UI.Hints
{
	/// <summary>
	/// UI экран для отображения подсказок
	/// </summary>
	[AddressableAutoKey("Hint Screen")]
	public class HintScreen : UIScreen
	{
		[Header("Components")]
		[SerializeField] private Image _hintImage;
		[SerializeField] private Button _closeButton;
		[SerializeField] private Button _upgradeHintButton;
		[SerializeField] private GameObject _upgradeHintButtonObject;
		[SerializeField] private GameObject _rewardedAdIcon;

		public Button.ButtonClickedEvent CloseButtonClicked => _closeButton.onClick;
		public Button.ButtonClickedEvent UpgradeHintButtonClicked => _upgradeHintButton.onClick;

		public void SetHintSprite(Sprite sprite)
		{
			if (_hintImage != null && sprite != null)
			{
				_hintImage.sprite = sprite;
			}
		}

		public void SetUpgradeButtonVisible(bool visible)
		{
			if (_upgradeHintButtonObject != null)
			{
				_upgradeHintButtonObject.SetActive(visible);
			}
		}

		public void SetUpgradeButtonInteractable(bool interactable)
		{
			if (_upgradeHintButton != null)
			{
				_upgradeHintButton.interactable = interactable;
			}
		}
	}
}