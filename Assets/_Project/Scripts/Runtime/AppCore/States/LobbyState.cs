using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.AppCore.Interfaces;
using Modules.BackButtonService;
using Modules.Mediator;
using Modules.StateMachine.Interfaces;
using Modules.UISystem;
using SeekAndSort.Runtime.Ads;
using SeekAndSort.Runtime.UI.Lobby;
using SeekAndSort.Runtime.Utilities;
using Zenject;

namespace SeekAndSort.Runtime.AppCore.States
{
	[UsedImplicitly]
	public class LobbyState : IState<IAppStateController>
	{
		private readonly IFactory<LobbyScreenFacade> _lobbyScreenFactory;
		private readonly IMediator                   _mediator;
		private readonly IUISystem                   _uiSystem;
		private readonly IBackButtonService          _backButtonService;
		private readonly BannerAd _bannerAd;

		private IDisposable          _backButtonHandler;
		private LobbyScreenFacade    _lobbyScreen;

		public IAppStateController Context { get; }

		public LobbyState(IAppStateController context,
		                  IFactory<LobbyScreenFacade> lobbyScreenFactory,
		                  IMediator mediator,
		                  IBackButtonService backButtonService,
		                  BannerAd bannerAd)
		{
			Context = context;

			_lobbyScreenFactory = lobbyScreenFactory;
			_mediator           = mediator;
			_backButtonService  = backButtonService;
			_bannerAd = bannerAd;
		}

		public async UniTask OnEnterAsync(CancellationToken cancellationToken = default)
		{
			_backButtonHandler = _backButtonService.RegisterHandler(AppMinimizer.Minimize);

			_lobbyScreen = _lobbyScreenFactory.Create();

			await _lobbyScreen.Initialize();
			
			_bannerAd.TryShow();
		}

		public async UniTask OnExitAsync(CancellationToken cancellationToken = default)
		{
			await _lobbyScreen.DisposeAsync();
		}

		public void Tick(float deltaTime)
		{ }

		public void Dispose()
		{
			_backButtonHandler.Dispose();
		}
	}
}