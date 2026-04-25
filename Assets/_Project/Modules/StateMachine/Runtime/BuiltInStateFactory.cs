using System;
using Modules.StateMachine.Interfaces;


namespace Modules.StateMachine
{
	internal class BuiltInStateFactory : IStateFactory
	{
		public IState Create<TContext> (Type stateType, TContext context) where TContext : IStateContext
		{
			return (IState)Activator.CreateInstance(stateType, context);
		}
	}
}
