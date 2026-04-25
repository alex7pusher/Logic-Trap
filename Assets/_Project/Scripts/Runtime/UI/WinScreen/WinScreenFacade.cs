using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.UISystem;

namespace SeekAndSort.Runtime.UI
{
	[UsedImplicitly]
	public class WinScreenFacade
	{
		private readonly IUISystem          _uiSystem;
		private readonly WinScreenPresenter _presenter;
		
		private WinScreen _screen;

		public WinScreenFacade (IUISystem uiSystem, WinScreenPresenter presenter)
		{
			_uiSystem  = uiSystem;
			_presenter = presenter;
		}
		
		public async UniTask Initialize()
		{
			_screen = await _uiSystem.SpawnScreen<WinScreen>();

			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);

			_presenter.WithScreen(_screen);
		}

		public async ValueTask DisposeAsync ()
		{
			await _presenter.DisposeAsync();
		}
	}
}