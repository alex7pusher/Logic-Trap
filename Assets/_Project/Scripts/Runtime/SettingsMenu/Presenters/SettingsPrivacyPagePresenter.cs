using System;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.BackButtonService;
using Modules.UISystem;
using SeekAndSort.Runtime.Configs;
using SeekAndSort.Runtime.PersistentData;
using SeekAndSort.Runtime.SettingsMenu.Dialogs;
using SeekAndSort.Runtime.SettingsMenu.Screens;
using UnityEngine;

namespace SeekAndSort.Runtime.SettingsMenu.Presenters
{
	[UsedImplicitly]
	public class SettingsPrivacyPagePresenter : ISettingsPagePresenter
	{
		private readonly IBackButtonService    _backButtonService;
		private readonly IUISystem             _uiSystem;
		private readonly LegalLinks            _legalLinks;
		private readonly UserData              _userData;
		private readonly PersistentDataMonitor _persistentDataMonitor;

		private SettingsPrivacyPage _page;

		private IDisposable _backButtonHandler;

		public event Action<ISettingsPagePresenter> Closed;

		public SettingsPrivacyPagePresenter (
			IBackButtonService backButtonService,
			IUISystem uiSystem,
			LegalLinks legalLinks,
			UserData userData,
			PersistentDataMonitor persistentDataMonitor
		)
		{
			_backButtonService     = backButtonService;
			_uiSystem              = uiSystem;
			_legalLinks            = legalLinks;
			_userData              = userData;
			_persistentDataMonitor = persistentDataMonitor;
		}

		// ReSharper disable once UnusedParameter.Global
		public void Initialize (SettingsMenuController context, SettingsPrivacyPage page)
		{
			_backButtonHandler = _backButtonService.RegisterHandler(Close);

			_page = page;

			_page.BackButtonClicked.AddListener(HandleBackButtonClicked);
			_page.PrivacyPolicyButtonClicked.AddListener(HandlePrivacyPolicyButtonClicked);
			_page.DeleteMyDataButtonClicked.AddListener(HandleDeleteMyDataButtonClicked);
		}

		private void Close ()
		{
			Dispose();

			_page.FadeOutAndDestroy().Forget();
			_page = null;

			Closed?.Invoke(this);
		}

		private void HandleBackButtonClicked ()
		{
			Close();
		}

		private void HandlePrivacyPolicyButtonClicked ()
		{
			string privacyPolicyLink = _legalLinks.PrivacyPolicyLink;

			if (string.IsNullOrEmpty(privacyPolicyLink))
			{
				Debug.LogError("Privacy policy link is empty");
				return;
			}

			Application.OpenURL(privacyPolicyLink);
		}

		private void HandleDeleteMyDataButtonClicked ()
		{
			ShowDeleteMyDataConfirmation().Forget();
		}

		private async UniTaskVoid ShowDeleteMyDataConfirmation ()
		{
			_page.SetInteractable(false);
			// _backButtonService.Suspend();

			DeleteMyDataConfirmationDialog dialog = await _uiSystem.SpawnDialog<DeleteMyDataConfirmationDialog>();

			switch (await dialog.WaitForResponse())
			{
				case DialogResponse.Confirmed:
					_persistentDataMonitor.Dispose();
					_userData.Reset();
					await ShowFarewellDialog();
					break;
				case DialogResponse.Canceled:
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}

			_page.SetInteractable(true);
			// _backButtonService.Resume();
		}

		private async UniTask ShowFarewellDialog ()
		{
			FarewellDialog farewellDialog = await _uiSystem.SpawnDialog<FarewellDialog>();

			await farewellDialog.WaitForDestroy();

			#if UNITY_EDITOR
			UnityEditor.EditorApplication.isPlaying = false;
			#else
			Application.Quit();
			#endif
		}

		public void Dispose ()
		{
			_backButtonHandler?.Dispose();

			if (_page)
			{
				_page.BackButtonClicked.RemoveListener(HandleBackButtonClicked);
				_page.PrivacyPolicyButtonClicked.RemoveListener(HandlePrivacyPolicyButtonClicked);
				_page.DeleteMyDataButtonClicked.RemoveListener(HandleDeleteMyDataButtonClicked);
			}
		}
	}
}
