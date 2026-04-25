using System;


namespace Modules.StateMachine.Interfaces
{
	internal interface IStateFactory
	{
		public IState Create<TContext> (Type stateType, TContext context) where TContext : IStateContext;
	}
}