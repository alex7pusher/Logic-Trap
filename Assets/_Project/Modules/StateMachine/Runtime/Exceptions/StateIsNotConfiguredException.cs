using System;


namespace Modules.StateMachine.Exceptions
{
	internal class StateIsNotConfiguredException : Exception
	{
		public StateIsNotConfiguredException (Type stateType)
			: base($"State '{stateType.Name}' is not configured.") {}
	}
}
