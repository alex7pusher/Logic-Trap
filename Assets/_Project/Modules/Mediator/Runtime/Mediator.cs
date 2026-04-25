using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Mediator.Wrappers;


namespace Modules.Mediator
{
	[UsedImplicitly]
	public class Mediator : IMediator
	{
		private readonly IServiceProvider _serviceProvider;

		private readonly IDictionary<Type, IRequestHandlerWrapper> _wrappers;

		public Mediator (IServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;
			_wrappers        = new Dictionary<Type, IRequestHandlerWrapper>();
		}

		public UniTask SendAsync<TRequest> (CancellationToken cancellationToken = default) where TRequest : class, IRequest, new()
		{
			return SendAsync(new TRequest(), cancellationToken);
		}

		public UniTask SendAsync (IRequest request, CancellationToken cancellationToken)
		{
			if (request == null)
			{
				throw new ArgumentNullException(nameof(request));
			}

			RequestHandlerWrapper wrapper = GetRequestHandlerWrapper(request.GetType());

			return wrapper.HandleAsync(request, _serviceProvider, cancellationToken);
		}

		public UniTask<TResponse> SendAsync<TResponse> (IRequest<TResponse> request, CancellationToken cancellationToken)
		{
			if (request == null)
			{
				throw new ArgumentNullException(nameof(request));
			}

			RequestHandlerWrapper<TResponse> wrapper = GetRequestHandlerWrapper<TResponse>(request.GetType());

			return wrapper.HandleAsync(request, _serviceProvider, cancellationToken);
		}

		private RequestHandlerWrapper<TResponse> GetRequestHandlerWrapper<TResponse> (Type requestType)
		{
			if (_wrappers.TryGetValue(requestType, out IRequestHandlerWrapper wrapper))
			{
				return (RequestHandlerWrapper<TResponse>)wrapper;
			}

			Type wrapperType = typeof(RequestHandlerWrapperImpl<,>).MakeGenericType(requestType, typeof(TResponse));

			wrapper = CreateRequestHandlerWrapper(wrapperType);

			_wrappers[requestType] = wrapper;

			return (RequestHandlerWrapper<TResponse>)wrapper;
		}

		private RequestHandlerWrapper GetRequestHandlerWrapper (Type requestType)
		{
			if (_wrappers.TryGetValue(requestType, out IRequestHandlerWrapper wrapper))
			{
				return (RequestHandlerWrapper)wrapper;
			}

			Type wrapperType = typeof(RequestHandlerWrapperImpl<>).MakeGenericType(requestType);

			wrapper = CreateRequestHandlerWrapper(wrapperType);

			_wrappers[requestType] = wrapper;

			return (RequestHandlerWrapper)wrapper;
		}

		private static IRequestHandlerWrapper CreateRequestHandlerWrapper (Type wrapperType)
		{
			return (IRequestHandlerWrapper)Activator.CreateInstance(wrapperType);
		}
	}
}
