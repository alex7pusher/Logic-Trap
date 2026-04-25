using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.AppCore;
using Modules.InputHandler;
using Modules.Mediator;
using Modules.UISystem;
using SeekAndSort.Runtime.Analytics.Events;
using SeekAndSort.Runtime.AppCore;
using SeekAndSort.Runtime.Mediator.Commands;
using SeekAndSort.Runtime.PersistentData;

namespace SeekAndSort.Runtime.Mediator.Handlers
{
    [UsedImplicitly]
    public class RestartLevelCommandHandler : IRequestHandler<RestartLevelCommand>
    {
        private readonly LevelStartedAnalyticsEvent _levelStartedAnalyticsEvent;
        private readonly AppStateController _appStateController;
        private readonly IInputHandler _inputHandler;
        private readonly IUISystem _uiSystem;
        private readonly UserData _userData;

        public RestartLevelCommandHandler(
            IInputHandler inputHandler,
            IUISystem uiSystem,
            UserData userData,
            LevelStartedAnalyticsEvent levelStartedAnalyticsEvent,
            AppStateController appStateController)
        {
            _inputHandler = inputHandler;
            _uiSystem = uiSystem;
            _userData = userData;
            _levelStartedAnalyticsEvent = levelStartedAnalyticsEvent;
            _appStateController = appStateController;
        }
        
        public async UniTask HandleAsync (RestartLevelCommand command, CancellationToken cancellationToken = default)
        {
            const float fadeDuration = 0.25f;

            using (_inputHandler.InputSuspended())
            {
                await _uiSystem.FadeInAsync(fadeDuration);

                _userData.IncreaseLevelStartCount();

                await _appStateController.GoToGameplay(cancellationToken);
            }

            _uiSystem.FadeOutAsync(fadeDuration).Forget();
        }

        public void Dispose()
        {
            
        }
    }
}