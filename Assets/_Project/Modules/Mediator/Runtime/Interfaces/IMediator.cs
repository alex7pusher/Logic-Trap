using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;


namespace Modules.Mediator
{
	[PublicAPI]
	public interface IMediator
	{
		public UniTask SendAsync<TRequest> (CancellationToken cancellationToken = default) where TRequest : class, IRequest, new();

		public UniTask SendAsync (IRequest request, CancellationToken cancellationToken = default);

		public UniTask<TResponse> SendAsync<TResponse> (IRequest<TResponse> request, CancellationToken cancellationToken = default);
	}
}
