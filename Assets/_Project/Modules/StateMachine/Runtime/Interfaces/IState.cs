using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;


namespace Modules.StateMachine.Interfaces
{
	[PublicAPI]
	public interface IState : IDisposable
	{
		public void Tick (float deltaTime);

		public UniTask OnExitAsync (CancellationToken cancellationToken = default);
	}

	[PublicAPI]
	public interface IState<out TContext> : IState where TContext : IStateContext
	{
		public TContext Context {get;}

		public UniTask OnEnterAsync (CancellationToken cancellationToken = default);
	}

	[PublicAPI]
	public interface IState<out TContext, in TPayload> : IState where TContext : IStateContext
	{
		public TContext Context {get;}

		public UniTask OnEnterAsync (TPayload payload, CancellationToken cancellationToken = default);
	}
}
