using JetBrains.Annotations;
using Modules.StateMachine;
using Modules.StateMachine.Interfaces;


namespace Modules.AppCore.Interfaces
{
	[PublicAPI]
	public interface IStateConfigurator
	{
		StateConfiguration ConfigureState<TState> () where TState : IState;
	}
}
