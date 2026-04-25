using UnityEngine;
using UnityEngine.UI;


namespace Modules.AudioService.Components
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Button))]
	internal sealed class ButtonSound : UIBehaviourSound<Button>
	{
		protected override void AddListener ()
		{
			Component.onClick.AddListener(PlaySfx);
		}
	}
}
