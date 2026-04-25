using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.StateMachine.Interfaces;


namespace Modules.StateMachine
{
	[PublicAPI]
	public class StateConfiguration
	{
		private readonly Dictionary<Enum, Type>       _stateTypeByTrigger = new();
		private readonly Dictionary<Type, IStateHook> _hooks              = new();

		private Action _beforeEnterHooks;
		private Action _afterEnterHooks;
		private Action _beforeExitHooks;
		private Action _afterExitHooks;

		internal StateScope Scope {get; private set;} = StateScope.Undefined;

		internal Type StateType {get; private set;}

		private StateConfiguration () {}

		internal static StateConfiguration Create<TState> () where TState : IState
		{
			Type stateType = typeof(TState);

			if (stateType.IsAbstract)
				throw new ArgumentException($"Cannot configure abstract state '{stateType.Name}'.");

			return new StateConfiguration { StateType = stateType };
		}

		public StateConfiguration AllowTransition<TState> (Enum trigger) where TState : IState
		{
			Type stateType = typeof(TState);

			if (stateType.IsAbstract)
				throw new ArgumentException($"Cannot configure abstract state '{stateType.Name}'.");

			if (_stateTypeByTrigger.TryAdd(trigger, stateType))
				return this;

			throw new ArgumentException($"State '{stateType.Name}' is already configured for '{trigger}' trigger.");
		}

		public StateConfiguration RegisterHook<TStateHook> () where TStateHook : class, IStateHook
		{
			RegisterHook(Activator.CreateInstance<TStateHook>());

			return this;
		}

		public StateConfiguration RegisterHook<TStateHook> (TStateHook hook) where TStateHook : class, IStateHook
		{
			Type hookType = typeof(TStateHook);

			if (_hooks.TryAdd(hookType, hook) == false)
				throw new ArgumentException($"Hook '{hookType.Name}' is already registered.");

			_beforeEnterHooks += hook.OnBeforeEnter;
			_afterEnterHooks  += hook.OnAfterEnter;
			_beforeExitHooks  += hook.OnBeforeExit;
			_afterExitHooks   += hook.OnAfterExit;

			return this;
		}

		public StateConfiguration UnregisterHook<TStateHook> () where TStateHook : class, IStateHook
		{
			Type hookType = typeof(TStateHook);

			if (_hooks.TryGetValue(hookType, out IStateHook hook) == false)
				throw new ArgumentException($"Hook '{hookType.Name}' is not registered.");

			UnregisterHook(hook);

			return this;
		}

		public StateConfiguration UnregisterHook<TStateHook> (TStateHook hook) where TStateHook : class, IStateHook
		{
			Type hookType = hook.GetType();

			if (_hooks.Remove(hookType) == false)
				throw new ArgumentException($"Hook '{hookType.Name}' is not registered.");

			_beforeEnterHooks -= hook.OnBeforeEnter;
			_afterEnterHooks  -= hook.OnAfterEnter;
			_beforeExitHooks  -= hook.OnBeforeExit;
			_afterExitHooks   -= hook.OnAfterExit;

			return this;
		}

		public void AsSingle ()
		{
			Scope = StateScope.Singleton;
		}

		public void AsTransient ()
		{
			Scope = StateScope.Transient;
		}

		internal bool TryGetTargetStateType (Enum trigger, out Type stateType)
		{
			return _stateTypeByTrigger.TryGetValue(trigger, out stateType);
		}

		internal IDisposable GetOnEnterHooksWrapper ()
		{
			return _hooks.Count == 0
				? null
				: new StateHooksWrapper(_beforeEnterHooks, _afterEnterHooks);
		}

		internal IDisposable GetOnExitHooksWrapper ()
		{
			return _hooks.Count == 0
				? null
				: new StateHooksWrapper(_beforeExitHooks, _afterExitHooks);
		}
	}
}
