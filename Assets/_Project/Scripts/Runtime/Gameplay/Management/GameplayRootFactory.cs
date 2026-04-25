using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using SeekAndSort.Runtime.Configs;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Zenject;

namespace SeekAndSort.Runtime.Gameplay.Management
{
	[UsedImplicitly]
	public class GameplayRootFactory
	{
		private readonly AssetReferenceProvider _assetReferenceProvider;
		private readonly IInstantiator          _instantiator;

		private AsyncOperationHandle<GameObject> _gameplayRootHandle;

		public GameplayRootFactory(AssetReferenceProvider assetReferenceProvider,
		                           IInstantiator instantiator)
		{
			_assetReferenceProvider = assetReferenceProvider;
			_instantiator           = instantiator;
		}

		public async UniTask<GameplayRoot> Create()
		{
			_gameplayRootHandle = _assetReferenceProvider
			                      .GameplayRoot.LoadAssetAsync();

			GameObject gameplayRoot = await _gameplayRootHandle;

			return _instantiator.InstantiatePrefabForComponent<GameplayRoot>(gameplayRoot);
		}

		public void Dispose()
		{
			Addressables.Release(_gameplayRootHandle);
		}
	}
}