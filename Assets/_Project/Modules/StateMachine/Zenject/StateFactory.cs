using System;
using JetBrains.Annotations;
using Modules.StateMachine.Interfaces;
using UnityEngine;
using Zenject;


namespace Modules.StateMachine.Zenject
{
	[UsedImplicitly]
	public class StateFactory : IStateFactory
	{
		private readonly IInstantiator _instantiator;

		public StateFactory (IInstantiator instantiator)
		{
			_instantiator = instantiator;
		}

		public IState Create<TContext> (Type stateType, TContext context) where TContext : IStateContext
		{
			try
			{
				return (IState)_instantiator.Instantiate(stateType, new object[] { context });
			} catch (Exception e)
			{
				Debug.LogException(e);

				throw;
			}
		}
	}
}
