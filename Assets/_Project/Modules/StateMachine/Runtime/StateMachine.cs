using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.StateMachine.Exceptions;
using Modules.StateMachine.Interfaces;
using UnityEngine;


namespace Modules.StateMachine
{
	[PublicAPI]
	public sealed class StateMachine<TContext> : IStateMachine, IDisposable where TContext : class, IStateContext
	{
		public event Action<Type> OnStateChanged;

		private TContext _context;
		private bool     _strictMode;

		private IStateFactory _stateFactory = new BuiltInStateFactory();

		private Dictionary<Type, StateConfiguration> _stateConfigurations = new();

		private readonly Dictionary<Type, IState> _states = new();

		private bool   HasContext   => _context is not null;
		private bool   IsStarted    => CurrentState is not null;
		public  IState CurrentState {get; private set;}

		public StateMachine () {}

		public StateMachine (TContext context)
		{
			_context = context;
		}

		public StateMachine<TContext> WithContext (TContext context)
		{
			if (HasContext)
				throw new InvalidOperationException("Context is already specified.");

			_context = context;

			return this;
		}

		public StateMachine<TContext> WithStrictMode (bool mode = true)
		{
			_strictMode = mode;

			return this;
		}

		public StateConfiguration Configure<TState> () where TState : IState
		{
			if (IsStarted)
				throw new InvalidOperationException("State machine is already started.");

			Type stateType = typeof(TState);

			if (_stateConfigurations.TryGetValue(stateType, out StateConfiguration configuration))
				return configuration;

			configuration = StateConfiguration.Create<TState>();

			_stateConfigurations.Add(stateType, configuration);

			return configuration;
		}

		public void Start<TState> () where TState : IState<TContext>
		{
			StartInternal<TState, object>(null);
		}

		public void Start<TState, TPayload> (TPayload payload) where TState : IState<TContext, TPayload> where TPayload : class
		{
			StartInternal<TState, TPayload>(payload);
		}

		void IStateMachine.SetStateFactory (IStateFactory stateFactory)
		{
			if (IsStarted)
				throw new InvalidOperationException("State factory cannot be changed is state machine is running.");

			_stateFactory = stateFactory;
		}

		public async UniTask FireAsync<TTrigger, TPayload> (TTrigger trigger, TPayload payload, CancellationToken cancellationToken = default)
			where TTrigger : Enum
		{
			if (IsStarted == false)
				throw new StateMachineNotStartedException<TContext>(this);

			StateConfiguration configuration = GetConfiguration(CurrentState);

			if (configuration.TryGetTargetStateType(trigger, out Type nextStateType) == false)
			{
				if (_strictMode)
					throw new StateTransitionIsNotAllowedException(CurrentState, trigger);

				return;
			}

			StateConfiguration nextStateConfiguration = GetConfiguration(nextStateType);

			await EnterStateAsync(nextStateConfiguration, payload, cancellationToken);
		}

		public async UniTask FireAsync<TTrigger> (TTrigger trigger, CancellationToken cancellationToken = default)
			where TTrigger : Enum
		{
			if (IsStarted == false)
				throw new StateMachineNotStartedException<TContext>(this);

			StateConfiguration configuration = GetConfiguration(CurrentState);

			if (configuration.TryGetTargetStateType(trigger, out Type nextStateType) == false)
			{
				if (_strictMode)
					throw new StateTransitionIsNotAllowedException(CurrentState, trigger);

				return;
			}

			StateConfiguration nextStateConfiguration = GetConfiguration(nextStateType);

			await EnterStateAsync<object>(nextStateConfiguration, null, cancellationToken);
		}

		public void Tick (float deltaTime)
		{
			CurrentState?.Tick(deltaTime);
		}

		private void StartInternal<TState, TPayload> (TPayload payload) where TState : IState where TPayload : class
		{
			if (IsStarted)
				throw new InvalidOperationException("State machine is already started.");

			if (HasContext == false)
				throw new ContextNotSpecifiedException<TContext>(this);

			Type stateType = typeof(TState);

			if (_stateConfigurations.TryGetValue(stateType, out StateConfiguration configuration) == false)
				throw new StateIsNotConfiguredException(stateType);

			EnterStateAsync(configuration, payload).Forget();
		}

		private async UniTask EnterStateAsync<TPayload> (StateConfiguration configuration, TPayload payload, CancellationToken cancellationToken = default)
		{
			if (IsStarted)
				await ExitCurrentStateAsync();

			CurrentState = GetState(configuration);

			switch (CurrentState)
			{
				case IState<TContext> plainState:
					using (configuration.GetOnEnterHooksWrapper())
					{
						try
						{
							await plainState.OnEnterAsync(cancellationToken);
						} catch (Exception e)
						{
							Debug.LogException(e);
							throw;
						}
					}

					break;
				case IState<TContext, TPayload> payloadedState:
					using (configuration.GetOnEnterHooksWrapper())
					{
						try
						{
							await payloadedState.OnEnterAsync(payload, cancellationToken);
						} catch (Exception e)
						{
							Debug.LogException(e);
							throw;
						}
					}

					break;
				default:
					throw new InvalidStateContractException<TContext, TPayload>(CurrentState);
			}

			OnStateChanged?.Invoke(configuration.StateType);
		}

		private StateConfiguration GetConfiguration (Type stateType)
		{
			if (_stateConfigurations.TryGetValue(stateType, out StateConfiguration configuration))
				return configuration;

			throw new StateIsNotConfiguredException(stateType);
		}

		private StateConfiguration GetConfiguration (IState state)
		{
			return GetConfiguration(state.GetType());
		}

		private async UniTask ExitCurrentStateAsync ()
		{
			try
			{
				StateConfiguration configuration = GetConfiguration(CurrentState);

				using (configuration.GetOnExitHooksWrapper())
				{
					await CurrentState.OnExitAsync();
				}

				if (configuration.Scope == StateScope.Transient)
					CurrentState.Dispose();

				CurrentState = null;
			} catch (Exception e)
			{
				Debug.LogException(e);
				throw;
			}
		}

		private IState GetState (StateConfiguration configuration)
		{
			Type stateType = configuration.StateType;

			IState state;

			switch (configuration.Scope)
			{
				case StateScope.Transient:
					return _stateFactory.Create(stateType, _context);
				case StateScope.Singleton when _states.TryGetValue(stateType, out state):
					return state;
				case StateScope.Singleton:
					state = _stateFactory.Create(stateType, _context);
					_states.Add(stateType, state);
					return state;
				case StateScope.Undefined:
				default:
					throw new StateScopeIsNotDefinedException(configuration.StateType);
			}
		}

		public void Dispose ()
		{
			foreach (IState state in _states.Values)
				state.Dispose();

			_states.Clear();
		}
	}
}
