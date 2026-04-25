using SeekAndSort.Runtime.Utilities;
using UnityEngine;
using Zenject;


namespace PieceOfArt.Runtime.Cheats
{
	[CreateAssetMenu(fileName = "Cheats Installer", menuName = ProjectUtils.ProjectName + "/Installers/Cheats Installer")]
	public class CheatsInstaller : ScriptableObjectInstaller
	{
		#if UNITY_EDITOR || DEVELOPMENT_BUILD
		[SerializeField] private CheatsInfoPopup _infoPopupPrefab;
		#endif

		public override void InstallBindings ()
		{
			#if UNITY_EDITOR || DEVELOPMENT_BUILD
			// Container.BindInstance(_infoPopupPrefab).AsSingle();

			Container.BindInterfacesAndSelfTo<ConsoleCheatService>()
			         .AsSingle()
			         .NonLazy();

			#else
			// Container.BindInterfacesTo<NoOpGameplayCheatsHelper>()
			//          .AsSingle();
			#endif
		}
	}
}
