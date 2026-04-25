using UnityEngine;
using UnityEngine.UI;

namespace SeekAndSort.Runtime.SettingsMenu.Widgets
{
	public class SoundToggle : MonoBehaviour
	{
		[SerializeField] private Toggle _toggle;

		[Space]
		[SerializeField] private Image _onSprite;
		[SerializeField] private Image _offSprite;

		public Toggle.ToggleEvent onValueChanged => _toggle.onValueChanged;

		private void Start ()
		{
			_toggle.onValueChanged.AddListener(UpdateGraphics);
		}

		private void UpdateGraphics (bool isOn)
		{
			_onSprite.gameObject.SetActive(isOn);
			_offSprite.gameObject.SetActive(!isOn);
		}

		private void OnDestroy ()
		{
			_toggle.onValueChanged.RemoveListener(UpdateGraphics);
		}

		public void SetIsOnWithoutNotify (bool isOn)
		{
			_toggle.SetIsOnWithoutNotify(isOn);

			UpdateGraphics(isOn);
		}
	}
}
