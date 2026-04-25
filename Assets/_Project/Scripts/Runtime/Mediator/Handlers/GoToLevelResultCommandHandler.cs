using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.AppCore.Interfaces;
using Modules.InputHandler;
using Modules.Mediator;
using SeekAndSort.Runtime.AppCore;
using SeekAndSort.Runtime.Mediator.Commands;

namespace SeekAndSort.Runtime.Mediator.Handlers
{
    [UsedImplicitly]
    public class GoToLevelResultCommandHandler : IRequestHandler<GoToLevelResultCommand>
    {
        private readonly IAppStateController _appStateController;
        private readonly IInputHandler _inputHandler;

        public GoToLevelResultCommandHandler (
            IAppStateController appStateController,
            IInputHandler inputHandler)
        {
            _appStateController = appStateController;
            _inputHandler       = inputHandler;
        }
        
        public async UniTask HandleAsync (GoToLevelResultCommand request, CancellationToken cancellationToken = default)
        {
            using (_inputHandler.InputSuspended())
            {
                await UniTask.Delay(TimeSpan.FromSeconds(0.75f), cancellationToken: cancellationToken);
            }

            await _appStateController.GoToLevelResult(request.Payload);
        }

        public void Dispose () {}
    }
}