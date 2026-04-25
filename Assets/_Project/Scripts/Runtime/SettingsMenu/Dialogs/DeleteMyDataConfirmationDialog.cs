using Modules.UISystem;
using UnityEngine;
using UnityEngine.UI;

namespace SeekAndSort.Runtime.SettingsMenu.Dialogs
{
	[AddressableAutoKey("Delete My Data Confirmation Dialog")]
	public class DeleteMyDataConfirmationDialog : UIDialog
	{
		[SerializeField] private Button _closeButton;

		protected override void OnAfterStart ()
		{
			base.OnAfterStart();

			_closeButton.onClick.AddListener(Cancel);
		}
	}
}
