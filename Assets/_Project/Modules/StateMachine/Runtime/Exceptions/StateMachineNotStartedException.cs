using System;
using Modules.StateMachine.Interfaces;


namespace Modules.StateMachine.Exceptions
{
	internal class StateMachineNotStartedException<TContext> : Exception where TContext : class, IStateContext
	{
		private static string GetMessage (StateMachine<TContext> stateMachine)
		{
			string typeName = typeof(StateMachine<TContext>).Name;

			return $"StateMachine '{typeName}' is not started. Call 'Start' method before using it.";
		}

		public StateMachineNotStartedException (StateMachine<TContext> stateMachine) : base(GetMessage(stateMachine)) {}
	}
}
