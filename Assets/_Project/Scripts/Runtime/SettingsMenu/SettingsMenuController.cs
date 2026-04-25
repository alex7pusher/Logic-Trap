using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.UISystem;
using SeekAndSort.Runtime.SettingsMenu.Presenters;
using SeekAndSort.Runtime.SettingsMenu.Screens;
using Zenject;

namespace SeekAndSort.Runtime.SettingsMenu
{
	[UsedImplicitly]
	public class SettingsMenuController : IDisposable
	{
		private readonly IUISystem _uiSystem;

		private readonly IFactory<SettingsMainPagePresenter>    _mainPagePresenterFactory;
		private readonly IFactory<SettingsPrivacyPagePresenter> _privacyPagePresenterFactory;

		private readonly HashSet<ISettingsPagePresenter> _pages = new();

		public SettingsMenuController (
			IUISystem uiSystem,
			IFactory<SettingsMainPagePresenter> mainPagePresenterFactory,
			IFactory<SettingsPrivacyPagePresenter> privacyPagePresenterFactory
		)
		{
			_uiSystem                    = uiSystem;
			_mainPagePresenterFactory    = mainPagePresenterFactory;
			_privacyPagePresenterFactory = privacyPagePresenterFactory;
		}

		public async UniTask ShowAsync ()
		{
			await ShowMainPageAsync();
		}

		private async UniTask ShowMainPageAsync ()
		{
			SettingsMainPage          page      = await _uiSystem.SpawnScreen<SettingsMainPage>();
			SettingsMainPagePresenter presenter = _mainPagePresenterFactory.Create();

			presenter.Initialize(this, page);

			_pages.Add(presenter);

			presenter.Closed += HandlePageClosed;
		}

		public async UniTask ShowPrivacySettingsPageAsync ()
		{
			SettingsPrivacyPage          page      = await _uiSystem.SpawnScreen<SettingsPrivacyPage>();
			SettingsPrivacyPagePresenter presenter = _privacyPagePresenterFactory.Create();

			presenter.Initialize(this, page);

			_pages.Add(presenter);

			presenter.Closed += HandlePageClosed;
		}

		private void HandlePageClosed (ISettingsPagePresenter presenter)
		{
			presenter.Closed -= HandlePageClosed;

			presenter.Dispose();

			_pages.Remove(presenter);
		}

		public void Dispose ()
		{
			foreach (ISettingsPagePresenter page in _pages)
			{
				page.Closed -= HandlePageClosed;

				page.Dispose();
			}

			_pages.Clear();
		}
	}
}
