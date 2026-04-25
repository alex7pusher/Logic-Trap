using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.AppCore.Interfaces;
using Modules.BackButtonService;
using Modules.InputHandler;
using Modules.StateMachine.Interfaces;
using Modules.UISystem;
using SeekAndSort.Runtime.Ads;
using SeekAndSort.Runtime.Gameplay.Management;
using SeekAndSort.Runtime.UI;
using Zenject;
using Object = UnityEngine.Object;

namespace SeekAndSort.Runtime.AppCore.States
{
	public record LevelResultPayload(GameplayRoot GameplayRoot);

	[UsedImplicitly]
	public class LevelResultState : IState<IAppStateController, LevelResultPayload>
	{
		private readonly IBackButtonService _backButtonService;
		private readonly BannerAd _bannerAd;
		private readonly IInputHandler _inputHandler;
		private readonly GenericInterstitialAd _interstitialAd;
		private readonly IUISystem _uiSystem;
		private readonly WinScreenFacade _winScreen;

		private IDisposable _backButtonHandler;
		private GameplayRoot _gameplayRoot;

		public LevelResultState(
			IAppStateController       context,
			IBackButtonService        backButtonService,
			IFactory<WinScreenFacade> winScreenFactory,
			IInputHandler             inputHandler,
			IUISystem                 uiSystem,
			GenericInterstitialAd     interstitialAd,
			BannerAd                  bannerAd)
		{
			Context = context;
			_backButtonService = backButtonService;
			_winScreen = winScreenFactory.Create();
			_inputHandler = inputHandler;
			_uiSystem = uiSystem;
			_interstitialAd = interstitialAd;
			_bannerAd = bannerAd;
		}

		public IAppStateController Context { get; }

		public async UniTask OnEnterAsync(LevelResultPayload payload, CancellationToken cancellationToken = new())
		{
			_gameplayRoot = payload.GameplayRoot;

			const float fadeDuration = 0.2f;

			using (_inputHandler.InputSuspended())
			{
				await _uiSystem.FadeInAsync(fadeDuration);

				await _winScreen.Initialize();
				_uiSystem.FadeOutAsync(fadeDuration).Forget();
			}

			_bannerAd.TryShow();

			// await _interstitialAd.TryShow(AdPlacement.WinScreen, 0.25f, cancellationToken);
		}

		public async UniTask OnExitAsync(CancellationToken cancellationToken = default)
		{
			await _winScreen.DisposeAsync();
			Object.Destroy(_gameplayRoot.gameObject);
		}

		public void Tick(float deltaTime)
		{
		}

		public void Dispose()
		{
		}
	}
}