using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.AppCore.Interfaces;
using Modules.InputHandler;
using Modules.Mediator;
using Modules.UISystem;
using SeekAndSort.Runtime.AppCore;
using SeekAndSort.Runtime.Mediator.Commands;
using SeekAndSort.Runtime.PersistentData;

namespace SeekAndSort.Runtime.Mediator.Handlers
{
	[UsedImplicitly]
	public class PlayLevelCommandHandler : IRequestHandler<PlayLevelCommand>
	{
		private readonly IUISystem           _uiSystem;
		private readonly IAppStateController _appStateController;
		private readonly UserData            _userData;
		private readonly IInputHandler       _inputHandler;

		public PlayLevelCommandHandler(
			IUISystem uiSystem,
			IAppStateController appStateController,
			UserData userData,
			IInputHandler inputHandler
		)
		{
			_uiSystem           = uiSystem;
			_appStateController = appStateController;
			_userData           = userData;
			_inputHandler       = inputHandler;
		}

		public async UniTask HandleAsync(PlayLevelCommand request, CancellationToken cancellationToken = default)
		{
			const float fadeDuration = 0.25f;

			using (_inputHandler.InputSuspended())
			{
				await _uiSystem.FadeInAsync(fadeDuration);

				await _appStateController.GoToGameplay(cancellationToken);
			}

			_uiSystem.FadeOutAsync(fadeDuration).Forget();
		}

		public void Dispose() { }
	}
}