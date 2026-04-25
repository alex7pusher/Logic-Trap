using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.AppCore.Interfaces;
using Modules.StateMachine;
using Modules.StateMachine.Interfaces;
using Zenject;


namespace Modules.AppCore.Zenject
{
	[UsedImplicitly]
	internal class AppStateControllerZenjectProxy : IAppStateController, IInitializable, ITickable
	{
		private readonly AppStateController _appStateController;

		public AppStateControllerZenjectProxy (AppStateController appStateController)
		{
			_appStateController = appStateController;
		}

		public StateConfiguration ConfigureState<TState> () where TState : IState
		{
			return _appStateController.ConfigureState<TState>();
		}

		public void Initialize ()
		{
			_appStateController.Initialize();
		}

		public void Tick ()
		{
			_appStateController.Tick();
		}

		public UniTask FireAsync<TTrigger> (TTrigger trigger, CancellationToken cancellationToken = default)
			where TTrigger : struct, Enum
		{
			return _appStateController.FireAsync(trigger, cancellationToken);
		}

		public UniTask FireAsync<TTrigger, TPayload> (TTrigger trigger, TPayload payload, CancellationToken cancellationToken = default)
			where TTrigger : struct, Enum
		{
			return _appStateController.FireAsync(trigger, payload, cancellationToken);
		}
	}
}
