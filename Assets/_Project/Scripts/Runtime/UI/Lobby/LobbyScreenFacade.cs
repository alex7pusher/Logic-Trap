using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.UISystem;

namespace SeekAndSort.Runtime.UI.Lobby
{
	[UsedImplicitly]
	public class LobbyScreenFacade : IAsyncDisposable
	{
		private readonly IUISystem            _uiSystem;
		private readonly LobbyScreenPresenter _presenter;

		private LobbyScreen _screen;

		public LobbyScreenFacade (IUISystem uiSystem, LobbyScreenPresenter presenter)
		{
			_uiSystem  = uiSystem;
			_presenter = presenter;
		}

		public async UniTask Initialize ()
		{
			_screen = await _uiSystem.SpawnScreen<LobbyScreen>();

			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);

			_presenter.WithScreen(_screen);
		}

		public async ValueTask DisposeAsync ()
		{
			await _presenter.DisposeAsync();
		}
	}
}