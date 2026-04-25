using System;


namespace Modules.StateMachine
{
	internal class StateHooksWrapper : IDisposable
	{
		private readonly Action _postExecutionHooks;

		public StateHooksWrapper (Action preExecutionHooks, Action postExecutionHooks)
		{
			preExecutionHooks?.Invoke();

			_postExecutionHooks = postExecutionHooks;
		}

		public void Dispose ()
		{
			_postExecutionHooks?.Invoke();
		}
	}
}
