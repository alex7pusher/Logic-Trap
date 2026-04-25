using System;
using Modules.StateMachine.Interfaces;


namespace Modules.StateMachine.Exceptions
{
	internal class ContextNotSpecifiedException<TContext> : Exception where TContext : class, IStateContext
	{
		private static string GetMessage (StateMachine<TContext> stateMachine)
		{
			string typeName   = stateMachine.GetType().Name;
			object methodName = nameof(StateMachine<TContext>.WithContext);

			return $"Context is not specified for '{typeName}'. Use '{methodName}' method to specify the context.";
		}

		public ContextNotSpecifiedException (StateMachine<TContext> stateMachine) : base(GetMessage(stateMachine)) {}
	}
}
