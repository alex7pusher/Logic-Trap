using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.UISystem;

namespace SeekAndSort.Runtime.UI.Hints
{
	/// <summary>
	/// Фасад для управления жизненным циклом HintScreen
	/// </summary>
	[UsedImplicitly]
	public class HintScreenFacade
	{
		private readonly IUISystem _uiSystem;
		private readonly HintScreenPresenter _presenter;

		private HintScreen _screen;

		public HintScreenFacade(IUISystem uiSystem, HintScreenPresenter presenter)
		{
			_uiSystem = uiSystem;
			_presenter = presenter;
		}

		public async UniTask Show()
		{
			if (_screen != null)
			{
				// Экран уже открыт
				return;
			}

			_screen = await _uiSystem.SpawnScreen<HintScreen>();
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);

			_presenter.WithScreen(_screen);
		}

		public async UniTask Hide()
		{
			if (_screen != null)
			{
				await _screen.FadeOutAndDestroy();
				_screen = null;
			}
		}

		public bool IsShown()
		{
			return _screen != null;
		}
	}
}