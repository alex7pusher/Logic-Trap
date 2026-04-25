using Modules.Segmentation.Core;
using UnityEngine;
using Zenject;


namespace Modules.Segmentation.Unity.Zenject
{
	[CreateAssetMenu(fileName = "Segmentation Installer", menuName = "Modules/Segmentation/Segmentation Installer")]
	internal class UnitySegmentationInstaller : ScriptableObjectInstaller
	{
		#if UNITY_EDITOR || DEVELOPMENT_BUILD
		[SerializeField] private SegmentationEditorSettings _editorSettings;
		[Space]
		#endif
		[SerializeField] private bool _verboseLogging;

		[Header("Environment Ids")]
		[SerializeField] private string _development;
		[SerializeField] private string _production;

		public override void InstallBindings ()
		{
			#if UNITY_EDITOR || DEVELOPMENT_BUILD
			EnvironmentId environmentId = new(_development);
			#else
			EnvironmentId environmentId = new(_production);
			#endif

			Container.Bind<IRemoteConfig>()
			         .To<UnityRemoteConfig>()
			         .AsSingle()
			         .WithArguments(environmentId);

			Container.BindInterfacesTo<SegmentationService>()
			         .AsSingle();

			Container.BindInterfacesTo<SegmentationInitialization>()
			         .AsSingle();

			#if UNITY_EDITOR || DEVELOPMENT_BUILD
			Container.BindInstance(_editorSettings).AsSingle();
			#endif
		}
	}
}
