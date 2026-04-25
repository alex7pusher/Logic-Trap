using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.AppCore.Interfaces;
using Modules.Bootstrap;
using Modules.Mediator;
using Modules.StateMachine.Interfaces;
using Modules.UISystem;
using SeekAndSort.Runtime.Analytics.Dispatchers;
using SeekAndSort.Runtime.Mediator.Commands;
using SeekAndSort.Runtime.UI;
using Zenject;

namespace SeekAndSort.Runtime.AppCore.States
{
    [UsedImplicitly]
    public class LoadingState : IState<IAppStateController>
    {
        private const float MIN_DISPLAY_TIME = 1.0f;
        
        private readonly Bootstrapper                 _bootstrapper;
        private readonly PlayTimeAnalyticsDispatcher  _playTimeAnalytics;
        private readonly IUISystem                    _uiSystem;
        private readonly IMediator                    _mediator;
        private readonly LoadingScreenController      _loadingScreenController;

        public IAppStateController Context { get; }

        public LoadingState(IAppStateController context,
                            Bootstrapper bootstrapper,
                            PlayTimeAnalyticsDispatcher playTimeAnalytics,
                            IUISystem uiSystem,
                            IFactory<LoadingScreenController> loadingScreenController,
                            IMediator mediator)
        {
            Context                  = context;
            _bootstrapper            = bootstrapper;
            _playTimeAnalytics       = playTimeAnalytics;
            _uiSystem                = uiSystem;
            _mediator                = mediator;
            _loadingScreenController = loadingScreenController.Create();
        }

        public async UniTask OnEnterAsync(CancellationToken cancellationToken = default)
        {
            LoadingScreen splashscreen = await _uiSystem.SpawnScreen<LoadingScreen>();
            _loadingScreenController.Initialize(splashscreen);

            await UniTask.WhenAll(
                UniTask.Delay(TimeSpan.FromSeconds(MIN_DISPLAY_TIME), cancellationToken: cancellationToken),
                _bootstrapper.BootstrapAsync()
            );

            _playTimeAnalytics.Start();

            await _mediator.SendAsync(new TryGoToLobbyFromLoadingCommand(), cancellationToken);
        }

        public async UniTask OnExitAsync(CancellationToken cancellationToken = default)
        {
            await _loadingScreenController.HideAsync();
        }

        public void Tick(float deltaTime)
        { }

        public void Dispose()
        { }
    }
}