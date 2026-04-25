using JetBrains.Annotations;
using SeekAndSort.Runtime.Configs;
using SeekAndSort.Runtime.LevelManagement;
using SeekAndSort.Runtime.PersistentData;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management
{
	[UsedImplicitly]
	public class GameplayFactory
	{
		private readonly LevelProvider  _levelProvider;
		private readonly UserData       _userData;
		private readonly GameplayConfig _gameplayConfig;

		public GameplayFactory(LevelProvider levelProvider, UserData userData, GameplayConfig gameplayConfig)
		{
			_levelProvider = levelProvider;
			_userData      = userData;
			_gameplayConfig = gameplayConfig;
		}

		public LevelAsset CreateLevelAsset(GameplayRoot gameplayRoot)
		{
			LevelSequence sequence = _levelProvider.GetLevelSequence();

			LevelAsset levelAsset = sequence.GetLevelAsset(_userData.CurrentLevelIndex);

			LevelAsset levelAssetInstance = Object.Instantiate(levelAsset, gameplayRoot.LevelRoot);

			if (levelAssetInstance.Is3D)
			{
				gameplayRoot.Camera.clearFlags = CameraClearFlags.Nothing;
			}
			else if (!levelAssetInstance.HasZeroPosition)
			{
				levelAssetInstance.transform.position += Vector3.down * 1280;
			}
				
			
			levelAssetInstance.LevelPiecePlacer.SetSnapping(_gameplayConfig.PieceSnapping);
			levelAssetInstance.SetGameplayCamera(gameplayRoot.Camera);

			Color levelBgColor = new(0, 0, 0, 0);
			
			if (levelAssetInstance.TryGetBgColor(out Color bgColor))
				levelBgColor = bgColor;

			gameplayRoot.SetBgColor(levelBgColor);

			return levelAssetInstance;
		}
	}
}