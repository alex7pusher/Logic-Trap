using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.StateMachine.Interfaces;


namespace Modules.AppCore.Interfaces
{
	[PublicAPI]
	public interface IAppStateController : IStateContext, IStateConfigurator
	{
		void Initialize ();

		void Tick ();

		UniTask FireAsync<TTrigger> (TTrigger trigger, CancellationToken cancellationToken = default)
			where TTrigger : struct, Enum;

		UniTask FireAsync<TTrigger, TPayload> (TTrigger trigger, TPayload payload, CancellationToken cancellationToken = default)
			where TTrigger : struct, Enum;
	}
}
