using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.AppCore.Interfaces;
using Modules.Mediator;
using SeekAndSort.Runtime.AppCore;
using SeekAndSort.Runtime.Mediator.Commands;

namespace SeekAndSort.Runtime.Mediator.Handlers
{
    [UsedImplicitly]
    public class ReloadLobbyCommandHandler : IRequestHandler<ReloadLobbyCommand>
    {
        private readonly IAppStateController _appStateController;

        public ReloadLobbyCommandHandler (IAppStateController appStateController)
        {
            _appStateController = appStateController;
        }
        
        public UniTask HandleAsync(ReloadLobbyCommand request, CancellationToken cancellationToken = default)
        {
            _appStateController.GoToLobby();

            return UniTask.CompletedTask;
        }

        public void Dispose()
        {
            
        }
    }
}