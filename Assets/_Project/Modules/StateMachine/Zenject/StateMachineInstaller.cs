using JetBrains.Annotations;
using Modules.StateMachine.Interfaces;
using Zenject;


namespace Modules.StateMachine.Zenject
{
	[UsedImplicitly]
	public class StateMachineInstaller : Installer<StateMachineInstaller>
	{
		public override void InstallBindings ()
		{
			Container.Bind(typeof(StateMachine<>))
			         .AsTransient()
			         .OnInstantiated(SetStateFactory);
		}

		private static void SetStateFactory (InjectContext injectContext, object stateMachine)
		{
			StateFactory stateFactory = injectContext.Container.Instantiate<StateFactory>();

			((IStateMachine)stateMachine).SetStateFactory(stateFactory);
		}
	}
}
