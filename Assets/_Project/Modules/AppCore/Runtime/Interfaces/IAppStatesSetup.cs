using System;


namespace Modules.AppCore.Interfaces
{
	public interface IAppStatesSetup
	{
		public Type InitialStateType {get;}

		void SetupStates (IStateConfigurator stateController);
	}
}
