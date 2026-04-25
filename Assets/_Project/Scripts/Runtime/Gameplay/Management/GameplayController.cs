using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Mediator;
using Modules.ScreenshotCapture;
using SeekAndSort.Runtime.AppCore.States;
using SeekAndSort.Runtime.Gameplay.Hints;
using SeekAndSort.Runtime.Gameplay.UI;
using SeekAndSort.Runtime.Mediator.Commands;
using SeekAndSort.Runtime.PersistentData;
using Zenject;
using Object = UnityEngine.Object;

namespace SeekAndSort.Runtime.Gameplay.Management
{
	[UsedImplicitly]
	public class GameplayController
	{
		private readonly GameplayFactory _gameplayFactory;
		private readonly GameplayRootFactory _gameplayRootFactory;
		private readonly IFactory<GameplayUIController> _gameplayUiControllerFactory;
		private readonly HintSystem _hintSystem;
		private readonly LevelProgressChecker _levelProgressChecker;
		private readonly IMediator _mediator;
		private readonly UserData _userData;
		private GameplayRoot _gameplayRoot;

		private GameplayUIController _gameplayUIController;
		private LevelAsset _levelAsset;

		public GameplayController(GameplayRootFactory            gameplayRootFactory,
		                          GameplayFactory                gameplayFactory,
		                          IFactory<GameplayUIController> gameplayUiControllerFactory,
		                          LevelProgressChecker           levelProgressChecker,
		                          IMediator                      mediator,
		                          UserData                       userData,
		                          HintSystem                     hintSystem)
		{
			_gameplayRootFactory = gameplayRootFactory;
			_gameplayFactory = gameplayFactory;
			_gameplayUiControllerFactory = gameplayUiControllerFactory;
			_levelProgressChecker = levelProgressChecker;
			_mediator = mediator;
			_userData = userData;
			_hintSystem = hintSystem;
		}

		public event Action OnLevelCompleted;

		public async UniTask Initialize(CancellationToken cancellationToken)
		{
			await SpawnGameplayElements(cancellationToken);

			_gameplayUIController.Setup(_gameplayRoot.GameplayUI);

			_hintSystem.SetCurrentLevel(_levelAsset.Id);
			_gameplayUIController.UpdateHintButton();

			_levelAsset.Setup(_gameplayUIController.BannerAdOffset);
			
			ScreenshotDataProvider.ScreenshotName = _levelAsset.Id;

			_levelProgressChecker.StartWork(_levelAsset.LevelPiecePlacer);
			_levelProgressChecker.OnAllPiecesCorrect += HandleLevelCompleted;
		}

		private async UniTask SpawnGameplayElements(CancellationToken cancellationToken = default)
		{
			_gameplayRoot = await _gameplayRootFactory.Create();

			_gameplayUIController = _gameplayUiControllerFactory.Create();
			_gameplayUIController.OnBackClicked += DestroyGameplayRoot;
			_gameplayUIController.OnRestartClicked += DestroyGameplayRoot;


			_levelAsset = _gameplayFactory.CreateLevelAsset(_gameplayRoot);

			await UniTask.Yield(PlayerLoopTiming.LastInitialization, cancellationToken);
		}

		public void DestroyGameplayRoot()
		{
			Object.Destroy(_gameplayRoot.gameObject);
		}

		private void HandleLevelCompleted()
		{
			Impl().Forget();
			return;

			async UniTask Impl()
			{
				await _levelAsset.ProcessLevelFinish();

				OnLevelCompleted?.Invoke();
				_userData.IncrementLevelIndex();
				_gameplayUIController.Hide();
				_mediator.SendAsync(new GoToLevelResultCommand(new LevelResultPayload(_gameplayRoot))).Forget();
			}
		}

		public void Dispose()
		{
			_gameplayUIController.OnBackClicked -= DestroyGameplayRoot;
			_gameplayUIController.OnRestartClicked -= DestroyGameplayRoot;

			_levelProgressChecker.OnAllPiecesCorrect -= HandleLevelCompleted;
			_levelProgressChecker.Dispose();

			_gameplayRootFactory.Dispose();
		}
	}
}