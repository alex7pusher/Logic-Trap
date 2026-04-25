using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.AppCore.Interfaces;
using Modules.Mediator;
using SeekAndSort.Runtime.Ads;
using SeekAndSort.Runtime.AppCore;
using SeekAndSort.Runtime.Mediator.Commands;

namespace SeekAndSort.Runtime.Mediator.Handlers
{
    [UsedImplicitly]
    public class GoToLobbyFromGameplayCommandHandler : IRequestHandler<GoToLobbyFromGameplayCommand>
    {
        private readonly IAppStateController _appStateController;
        private readonly GenericInterstitialAd _interstitialAd;

        public GoToLobbyFromGameplayCommandHandler (IAppStateController appStateController, GenericInterstitialAd interstitialAd)
        {
            _appStateController = appStateController;
            _interstitialAd = interstitialAd;
        }

        public async UniTask HandleAsync (GoToLobbyFromGameplayCommand command, CancellationToken cancellationToken = default)
        {
            await _interstitialAd.TryShow(AdPlacement.GameScreen, 0.25f, cancellationToken);
            
            _appStateController.GoToLobby();
        }

        public void Dispose () {}
    }
}