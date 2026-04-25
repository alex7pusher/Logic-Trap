using UnityEngine;
using UnityEngine.UI;


namespace Modules.AudioService.Components
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Toggle))]
	internal sealed class ToggleSound : UIBehaviourSound<Toggle>
	{
		[SerializeField] private bool _playOnToggleOn  = true;
		[SerializeField] private bool _playOnToggleOff = true;

		protected override void AddListener ()
		{
			Component.onValueChanged.AddListener(PlaySfx);
		}

		private void PlaySfx (bool isOn)
		{
			switch (isOn)
			{
				case true when _playOnToggleOn:
				case false when _playOnToggleOff:
					PlaySfx();
					break;
			}
		}
	}
}
