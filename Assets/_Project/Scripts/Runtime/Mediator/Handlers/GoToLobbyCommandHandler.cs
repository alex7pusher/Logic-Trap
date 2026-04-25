using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.AppCore.Interfaces;
using Modules.InputHandler;
using Modules.Mediator;
using Modules.UISystem;
using SeekAndSort.Runtime.AppCore;
using SeekAndSort.Runtime.Mediator.Commands;

namespace SeekAndSort.Runtime.Mediator.Handlers
{
	[UsedImplicitly]
	public class GoToLobbyCommandHandler : IRequestHandler<GoToLobbyCommand>
	{
		private readonly IAppStateController _appStateController;
		private readonly IInputHandler       _inputHandler;
		private readonly IUISystem           _uiSystem;

		public GoToLobbyCommandHandler(IAppStateController appStateController,
		                               IInputHandler inputHandler,
		                               IUISystem uiSystem)
		{
			_appStateController = appStateController;
			_inputHandler       = inputHandler;
			_uiSystem           = uiSystem;
		}

		public async UniTask HandleAsync(GoToLobbyCommand request, CancellationToken cancellationToken = new())
		{
			const float fadeDuration = 0.25f;

			using (_inputHandler.InputSuspended())
			{
				await _uiSystem.FadeInAsync(fadeDuration);

				_appStateController.GoToLobby();
			}

			_uiSystem.FadeOutAsync(fadeDuration).Forget();
		}

		public void Dispose()
		{ }
	}
}