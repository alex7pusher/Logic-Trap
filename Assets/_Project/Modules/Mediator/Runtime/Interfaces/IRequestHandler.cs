using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;


namespace Modules.Mediator
{
	[PublicAPI]
	public interface IRequestHandler<in TRequest> : IDisposable where TRequest : IRequest
	{
		UniTask HandleAsync (TRequest request, CancellationToken cancellationToken = default);
	}

	[PublicAPI]
	public interface IRequestHandler<in TRequest, TResponse> : IDisposable where TRequest : IRequest<TResponse>
	{
		UniTask<TResponse> HandleAsync (TRequest request, CancellationToken cancellationToken = default);
	}
}
