using System;
using JetBrains.Annotations;
using Modules.AppCore.Interfaces;
using SeekAndSort.Runtime.AppCore.States;

namespace SeekAndSort.Runtime.AppCore
{
	[UsedImplicitly]
	public class AppStatesSetup : IAppStatesSetup
	{
		public Type InitialStateType => typeof(LoadingState);

		public void SetupStates (IStateConfigurator configurator)
		{
			configurator.ConfigureState<LoadingState>()
			            .AllowTransition<GameplayState>(AppCoreStateTrigger.Gameplay)
			            .AllowTransition<LobbyState>(AppCoreStateTrigger.Lobby)
			            .AsTransient();

			configurator.ConfigureState<LobbyState>()
			            .AllowTransition<GameplayState>(AppCoreStateTrigger.Gameplay)
						.AllowTransition<LobbyState>(AppCoreStateTrigger.Lobby)
			            .AsTransient();

			configurator.ConfigureState<GameplayState>()
			            .AllowTransition<GameplayState>(AppCoreStateTrigger.Gameplay)
			            .AllowTransition<LobbyState>(AppCoreStateTrigger.Lobby)
			            .AllowTransition<LevelResultState>(AppCoreStateTrigger.LevelResult)
			            .AsTransient();

			configurator.ConfigureState<LevelResultState>()
			            .AllowTransition<GameplayState>(AppCoreStateTrigger.Gameplay)
			            .AllowTransition<LobbyState>(AppCoreStateTrigger.Lobby)
			            .AsTransient();
		}
	}
}
