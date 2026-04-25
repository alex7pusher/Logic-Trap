namespace Modules.StateMachine.Interfaces
{
	public interface IStateHook
	{
		void OnBeforeEnter ();
		void OnAfterEnter ();
		void OnBeforeExit ();
		void OnAfterExit ();
	}
}
