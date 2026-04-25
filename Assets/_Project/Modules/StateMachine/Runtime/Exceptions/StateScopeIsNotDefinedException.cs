using System;


namespace Modules.StateMachine.Exceptions
{
	internal class StateScopeIsNotDefinedException : Exception
	{
		private static string GetMessage (Type stateType)
		{
			return string.Format("State scope is not defined: {0}. Use {1}.{2} or {3}.{4} methods to define the scope.",
				stateType.Name,
				nameof(StateConfiguration),
				nameof(StateConfiguration.AsTransient),
				nameof(StateConfiguration),
				nameof(StateConfiguration.AsSingle)
			);
		}

		public StateScopeIsNotDefinedException (Type stateType) : base(GetMessage(stateType)) {}
	}
}
