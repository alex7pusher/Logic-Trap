using System;
using System.Threading;
using Cysharp.Threading.Tasks;


namespace Modules.Mediator.Wrappers
{
	internal interface IRequestHandlerWrapper {}

	internal abstract class RequestHandlerWrapper : IRequestHandlerWrapper
	{
		public abstract UniTask HandleAsync (IRequest request, IServiceProvider serviceProvider, CancellationToken cancellationToken);
	}

	internal abstract class RequestHandlerWrapper<TResponse> : IRequestHandlerWrapper
	{
		public abstract UniTask<TResponse> HandleAsync (IRequest<TResponse> request, IServiceProvider serviceProvider, CancellationToken cancellationToken);
	}

	internal class RequestHandlerWrapperImpl<TRequest> : RequestHandlerWrapper where TRequest : IRequest
	{
		public override async UniTask HandleAsync (IRequest request, IServiceProvider serviceProvider, CancellationToken cancellationToken)
		{
			IRequestHandler<TRequest> requestHandler = (IRequestHandler<TRequest>)serviceProvider.GetService(typeof(IRequestHandler<TRequest>));

			if (requestHandler == null)
			{
				throw new InvalidOperationException($"Handler for request of type {typeof(TRequest)} not found");
			}

			await requestHandler.HandleAsync((TRequest)request, cancellationToken);

			requestHandler.Dispose();
		}
	}

	internal class RequestHandlerWrapperImpl<TRequest, TResponse> : RequestHandlerWrapper<TResponse> where TRequest : IRequest<TResponse>
	{
		public override async UniTask<TResponse> HandleAsync (IRequest<TResponse> request, IServiceProvider serviceProvider, CancellationToken cancellationToken)
		{
			Type serviceType = typeof(IRequestHandler<TRequest, TResponse>);

			IRequestHandler<TRequest, TResponse> handler = (IRequestHandler<TRequest, TResponse>)serviceProvider.GetService(serviceType);

			if (handler == null)
			{
				throw new InvalidOperationException($"Handler for request of type {typeof(TRequest)} not found");
			}

			TResponse response = await handler.HandleAsync((TRequest)request, cancellationToken);

			handler.Dispose();

			return response;
		}
	}
}
