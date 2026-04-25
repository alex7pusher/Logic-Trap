using UnityEngine;
using Zenject;


namespace Modules.InputHandler
{
	[CreateAssetMenu(fileName = "Input Handler Installer", menuName = "Systems/Input Handler/Installer")]
	internal class InputHandlerInstaller : ScriptableObjectInstaller
	{
		[SerializeField] private InputHandler _inputHandlerPrefab;

		public override void InstallBindings ()
		{
			Container.Bind<IInputHandler>()
			         .To<InputHandler>()
			         .FromComponentInNewPrefab(_inputHandlerPrefab)
			         .WithGameObjectName("Input Handler")
			         .AsSingle()
			         .NonLazy();
		}
	}
}
