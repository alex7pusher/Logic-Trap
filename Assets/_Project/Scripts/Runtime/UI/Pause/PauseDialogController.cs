using System;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Mediator;
using Modules.UISystem;
using SeekAndSort.Runtime.Ads;
using SeekAndSort.Runtime.Mediator.Commands;

namespace SeekAndSort.Runtime.UI.Pause
{
    [UsedImplicitly]
    public class PauseDialogController
    {
        private readonly IMediator _mediator;
        private readonly IUISystem _uiSystem;
        private readonly GenericInterstitialAd _interstitialAd;

        private PauseDialog _pauseDialog;
        private DialogResponse? _dialogResponse;

        public event Action OnRestartClicked;
        public event Action OnLeaveClicked;

        public PauseDialogController(IMediator mediator, IUISystem uiSystem, GenericInterstitialAd interstitialAd)
        {
            _mediator = mediator;
            _uiSystem = uiSystem;
            _interstitialAd = interstitialAd;
        }

        public async UniTask Show()
        {
            await _interstitialAd.TryShow(AdPlacement.PauseMenu, 0.25f);
            
            _pauseDialog = await _uiSystem.SpawnDialog<PauseDialog>();
            
            _pauseDialog.LobbyButtonClicked.AddListener(GoToLobby);
            _pauseDialog.RestartButtonClicked.AddListener(RestartLevel);
            _pauseDialog.CloseButtonClicked.AddListener(OnDialogClosed);
            
            await WaitForResult();
        }
        
        private void GoToLobby ()
        {
            Impl().Forget();
            return;

            
            async UniTaskVoid Impl ()
            {
                _dialogResponse = DialogResponse.Confirmed;
                await _pauseDialog.FadeOutAndDestroy()
                    .WaitForDestroy();
                
                OnLeaveClicked?.Invoke();

                await _mediator.SendAsync(new GoToLobbyFromPauseCommand());
            }
        }

        private void RestartLevel ()
        {
            OnRestartClicked?.Invoke();
            
            Impl().Forget();
            return;

            async UniTaskVoid Impl ()
            {
                await _pauseDialog.FadeOutAndDestroy().WaitForDestroy();

                await _mediator.SendAsync(new RestartLevelCommand());

                _dialogResponse = DialogResponse.Confirmed;
            }
        }
        
        private void OnDialogClosed ()
        {
            _dialogResponse = DialogResponse.Canceled;
        }
        
        private async UniTask<DialogResponse> WaitForResult ()
        {
            await UniTask.WaitUntil(() => _dialogResponse.HasValue);

            return _dialogResponse!.Value;
        }
    }
}