using System;
using System.Reflection;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.AppCore.Interfaces;
using Modules.StateMachine;
using Modules.StateMachine.Interfaces;
using UnityEngine;


namespace Modules.AppCore
{
	[PublicAPI]
	public sealed class AppStateController : IAppStateController
	{
		private readonly StateMachine<IAppStateController> _stateMachine;

		private readonly IAppStatesSetup _statesSetup;

		public AppStateController (StateMachine<IAppStateController> stateMachine, IAppStatesSetup statesSetup)
		{
			_stateMachine = stateMachine.WithContext(this)
			                            .WithStrictMode();

			_statesSetup = statesSetup;
		}

		public StateConfiguration ConfigureState<TState> () where TState : IState
		{
			return _stateMachine.Configure<TState>();
		}

		public void Initialize ()
		{
			_statesSetup.SetupStates(this);

			Start();
		}

		private void Start ()
		{
			Type       stateMachineType = typeof(StateMachine<IAppStateController>);
			MethodInfo startMethod      = stateMachineType.GetMethod(nameof(StateMachine<IAppStateController>.Start), new Type[] {});
			MethodInfo genericStart     = startMethod!.MakeGenericMethod(_statesSetup.InitialStateType);

			genericStart.Invoke(_stateMachine, null);
		}

		public void Tick ()
		{
			_stateMachine.Tick(Time.deltaTime);
		}

		public async UniTask FireAsync<TTrigger> (TTrigger trigger, CancellationToken cancellationToken = default)
			where TTrigger : struct, Enum
		{
			await _stateMachine.FireAsync(trigger, cancellationToken);
		}

		public async UniTask FireAsync<TTrigger, TPayload> (TTrigger trigger, TPayload payload, CancellationToken cancellationToken = default)
			where TTrigger : struct, Enum
		{
			await _stateMachine.FireAsync(trigger, payload, cancellationToken);
		}
	}
}
