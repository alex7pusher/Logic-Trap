using System;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.BackButtonService;
using SeekAndSort.Runtime.Configs;
using SeekAndSort.Runtime.Preferences;
using SeekAndSort.Runtime.SettingsMenu.Screens;
using UnityEngine;

namespace SeekAndSort.Runtime.SettingsMenu.Presenters
{
	[UsedImplicitly]
	public class SettingsMainPagePresenter : ISettingsPagePresenter
	{
		private readonly IBackButtonService     _backButtonService;
		private readonly PreferencesService     _preferences;
		private readonly LegalLinks             _legalLinks;

		private SettingsMainPage _page;

		private IDisposable            _backButtonHandler;
		private SettingsMenuController _context;

		public event Action<ISettingsPagePresenter> Closed;

		public SettingsMainPagePresenter (
			IBackButtonService backButtonService,
			PreferencesService preferences,
			LegalLinks legalLinks
		)
		{
			_backButtonService = backButtonService;
			_preferences       = preferences;
			_legalLinks        = legalLinks;
		}

		public void Initialize (SettingsMenuController context, SettingsMainPage page)
		{
			_context           = context;
			_backButtonHandler = _backButtonService.RegisterHandler(Close);

			_page = page;

			_page.SetSoundToggleState(_preferences.IsSoundEnabled);

			_page.BackButtonClicked.AddListener(HandleBackButtonClicked);
			_page.TermsOfUseButtonClicked.AddListener(HandleTermsOfUseButtonClicked);
			_page.PrivacySettingsButtonClicked.AddListener(HandlePrivacySettingsButtonClicked);
			_page.SoundToggled.AddListener(HandlesSoundSwitchToggled);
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

		private void HandleTermsOfUseButtonClicked ()
		{
			string termsOfUseLink = _legalLinks.TermsOfUseLink;

			if (string.IsNullOrEmpty(termsOfUseLink))
			{
				Debug.LogError("Terms of use link is empty");
				return;
			}

			Application.OpenURL(termsOfUseLink);
		}

		private void HandlePrivacySettingsButtonClicked ()
		{
			_context.ShowPrivacySettingsPageAsync().Forget();
		}

		private void HandlesSoundSwitchToggled (bool isOn)
		{
			_preferences.SetSoundEnabled(isOn);
		}

		public void Dispose ()
		{
			_backButtonHandler?.Dispose();

			if (_page)
			{
				_page.BackButtonClicked.RemoveListener(HandleBackButtonClicked);
				_page.TermsOfUseButtonClicked.RemoveListener(HandleTermsOfUseButtonClicked);
				_page.PrivacySettingsButtonClicked.RemoveListener(HandlePrivacySettingsButtonClicked);
				_page.SoundToggled.RemoveListener(HandlesSoundSwitchToggled);
			}
		}
	}
}
