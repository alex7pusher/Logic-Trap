using SeekAndSort.Runtime.Gameplay.Management;
using SeekAndSort.Runtime.Utilities;
using SeekAndSort.Runtime.Segmentation.SettingsWrapper;
using UnityEngine;
using Zenject;

namespace SeekAndSort.Runtime.LevelManagement
{
	[CreateAssetMenu(fileName = "Level Management Installer",
		menuName = ProjectUtils.ProjectName + "/Level Management Installer")]
	public class LevelManagementInstaller : ScriptableObjectInstaller
	{
		[SerializeField] private LevelSequenceCollection  _levelSequenceCollection;

		public override void InstallBindings()
		{
			// New bindings for provider flow
			Container.BindInstance(_levelSequenceCollection).AsSingle();
			
			Container.Bind<LevelProvider>().AsSingle();
		}
	}
}