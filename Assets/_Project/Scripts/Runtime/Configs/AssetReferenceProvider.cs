using Modules.Configs;
using SeekAndSort.Runtime.Utilities;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace SeekAndSort.Runtime.Configs
{
	[CreateAssetMenu(fileName = "Asset Reference Provider",
		menuName = ProjectUtils.ProjectName + "/Configs/Asset Reference Provider")]
	public class AssetReferenceProvider : Config
	{
		[SerializeField] private AssetReferenceGameObject _gameplayRoot;

		public AssetReferenceGameObject GameplayRoot => _gameplayRoot;
	}
}