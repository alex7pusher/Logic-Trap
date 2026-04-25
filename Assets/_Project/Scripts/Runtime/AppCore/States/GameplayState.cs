using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.AppCore.Interfaces;
using Modules.BackButtonService;
using Modules.Mediator;
using Modules.StateMachine.Interfaces;
using SeekAndSort.Runtime.Analytics.Events;
using SeekAndSort.Runtime.Gameplay.Management;
using SeekAndSort.Runtime.PersistentData;
using UnityEngine;
using Zenject;

namespace SeekAndSort.Runtime.AppCore.States
{
	[UsedImplicitly]
	public class GameplayState : IState<IAppStateController>
	{
		private readonly IBackButtonService _backButtonService;
		private readonly IFactory<GameplayController> _gameplayControllerFactory;
		private readonly LevelStartedAnalyticsEvent _levelStartedAnalyticsEvent;
		private readonly LevelCompletedAnalyticsEvent _levelCompletedAnalyticsEvent;
		private readonly UserData _userData;
		private readonly IMediator          _mediator;
		private readonly GameplayController _gameplayController;

		private IDisposable _backButtonHandler;
		private int _currentLevelIndex;

		public IAppStateController Context { get; }

		public GameplayState(IAppStateController context,
		                     IBackButtonService backButtonService,
		                     IFactory<GameplayController> gameplayControllerFactory,
		                     LevelStartedAnalyticsEvent levelStartedAnalyticsEvent,
		                     LevelCompletedAnalyticsEvent levelCompletedAnalyticsEvent,
		                     UserData userData,
		                     IMediator mediator)
		{
			Context             = context;
			_backButtonService  = backButtonService;
			_gameplayControllerFactory = gameplayControllerFactory;
			_levelStartedAnalyticsEvent = levelStartedAnalyticsEvent;
			_levelCompletedAnalyticsEvent = levelCompletedAnalyticsEvent;
			_userData = userData;
			_mediator           = mediator;
			_gameplayController = gameplayControllerFactory.Create();
		}

		public async UniTask OnEnterAsync(CancellationToken cancellationToken = default)
		{
			_backButtonHandler = _backButtonService.RegisterHandler(GoToLobby);

			_currentLevelIndex = _userData.CurrentLevelIndex;
			_levelStartedAnalyticsEvent.Dispatch(_currentLevelIndex);
			await _gameplayController.Initialize(cancellationToken);

			_gameplayController.OnLevelCompleted += HandleLevelCompleted;
		}

		public void Tick(float deltaTime)
		{
			// _gameplayController.Tick(deltaTime);
		}

		private void HandleLevelCompleted()
		{
			_levelCompletedAnalyticsEvent.Dispatch(_currentLevelIndex);
		}

		public UniTask OnExitAsync(CancellationToken cancellationToken = default)
		{
			Debug.Log("Exit GameplayState");
			_gameplayController.Dispose();
			return UniTask.CompletedTask;
		}

		private void GoToLobby()
		{
			_gameplayController.DestroyGameplayRoot();
			Context.GoToLobby();
		}

		public void Dispose()
		{
			_backButtonHandler?.Dispose();
		}
	}
}