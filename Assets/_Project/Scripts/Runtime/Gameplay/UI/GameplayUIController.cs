using System;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Mediator;
using Modules.UISystem.SafeArea;
using SeekAndSort.Runtime.Ads;
using SeekAndSort.Runtime.Mediator.Commands;
using SeekAndSort.Runtime.UI.Pause;
using SeekAndSort.Runtime.Gameplay.Hints;
using SeekAndSort.Runtime.UI.Hints;
using UnityEngine;
using Zenject;

namespace SeekAndSort.Runtime.Gameplay.UI
{
    [UsedImplicitly]
    public class GameplayUIController
    {
        private readonly IMediator _mediator;
        private readonly IFactory<PauseDialogController> _pauseDialogFactory;
        private readonly HintSystem _hintSystem;
        private readonly HintScreenFacade _hintScreenFacade;
        private readonly BannerAd _bannerAd;

        private GameplayUI _gameplayUI;
        
        public float BannerAdOffset { get; private set; }

        public event Action OnBackClicked;
        public event Action OnRestartClicked;

        public GameplayUIController(
            IMediator mediator, 
            BannerAd  bannerAd,
            IFactory<PauseDialogController> pauseDialogFactory,
            HintSystem hintSystem,
            HintScreenFacade hintScreenFacade)
        {
            _mediator = mediator;
            _bannerAd = bannerAd;
            _pauseDialogFactory = pauseDialogFactory;
            _hintSystem = hintSystem;
            _hintScreenFacade = hintScreenFacade;
        }

        public void Setup(GameplayUI gameplayUI)
        {
            _gameplayUI = gameplayUI;

            _gameplayUI.PauseButtonClicked.AddListener(HandlePauseClicked);
            _gameplayUI.BackButtonClicked.AddListener(HandleBackClicked);
            _gameplayUI.HintButtonClicked.AddListener(HandleHintClicked);
            
            if (_bannerAd.IsShowing)
            {
                Canvas canvas = _gameplayUI.GetComponentInParent<Canvas>(); // TODO Refactor: this
                BannerAdOffset = (180.0F - SafeAreaUtilities.BottomMargin) / canvas.scaleFactor; // TODO Refactor: magic value
            }
        }
        
        public void UpdateHintButton()
        {
            if (_gameplayUI == null)
            {
                return;
            }

            bool hasHints = _hintSystem.HasHintsForCurrentLevel();
            _gameplayUI.HintButton.SetVisible(hasHints);

            if (hasHints)
            {
                bool hasUnlockedHint = _hintSystem.HasAnyUnlockedHint();
                _gameplayUI.HintButton.SetRewardedBadgeVisible(!hasUnlockedHint);
            }
        }

        public void Hide()
        {
            _gameplayUI.gameObject.SetActive(false);
        }

        private void HandleBackClicked()
        {
            OnBackClicked?.Invoke();
            _mediator.SendAsync(new GoToLobbyFromGameplayCommand()).Forget();
        }

        private void HandlePauseClicked()
        {
            PauseDialogController pauseDialogController = _pauseDialogFactory.Create();

            pauseDialogController.OnRestartClicked += () => OnRestartClicked?.Invoke();
            pauseDialogController.OnLeaveClicked += () => OnBackClicked?.Invoke();
            pauseDialogController.Show().Forget();
        }

        private void HandleHintClicked()
        {
            ShowHint().Forget();
        }

        private async UniTaskVoid ShowHint()
        {
            bool hasUnlockedHint = _hintSystem.HasAnyUnlockedHint();
            
            if (!hasUnlockedHint)
            {
                bool success = await _hintSystem.TryUnlockNextHint();
                if (!success)
                {
                    return;
                }

                UpdateHintButton();
            }
            
            await _hintScreenFacade.Show();
        }
    }
}