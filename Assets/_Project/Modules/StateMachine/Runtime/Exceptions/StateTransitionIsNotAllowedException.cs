using System;
using Modules.StateMachine.Interfaces;


namespace Modules.StateMachine.Exceptions
{
	internal class StateTransitionIsNotAllowedException : Exception
	{
		private static string GetMessage (IState state, Enum trigger)
		{
			return string.Format(
				"State '{0}' does not allow transition by '{1}' trigger.",
				state.GetType().Name,
				trigger
			);
		}

		public StateTransitionIsNotAllowedException (IState state, Enum trigger)
			: base(GetMessage(state, trigger)) {}
	}
}
