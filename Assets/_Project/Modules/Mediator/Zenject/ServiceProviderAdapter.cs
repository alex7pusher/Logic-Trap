using System;
using Zenject;


namespace Modules.Mediator.Zenject
{
	internal class ServiceProviderAdapter : IServiceProvider
	{
		private readonly DiContainer _container;

		internal ServiceProviderAdapter (DiContainer container)
		{
			_container = container ?? throw new ArgumentNullException(nameof(container));
		}

		public object GetService (Type serviceType)
		{
			return _container.Resolve(serviceType);
		}
	}
}
