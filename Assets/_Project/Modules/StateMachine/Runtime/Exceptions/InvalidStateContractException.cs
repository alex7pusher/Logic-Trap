using System;
using Modules.StateMachine.Interfaces;


namespace Modules.StateMachine.Exceptions
{
	internal class InvalidStateContractException<TContext, TPayload> : Exception where TContext : class, IStateContext
	{
		private static string GetMessage (IState state)
		{
			return string.Format(
				"State '{0}' does not implement neither {1}<{2}> or {1}<{2}, {3}>.",
				state.GetType().Name,
				nameof(IState),
				typeof(TContext).Name,
				typeof(TPayload).Name
			);
		}

		public InvalidStateContractException (IState state) : base(GetMessage(state)) {}
	}
}
