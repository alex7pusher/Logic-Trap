using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using JetBrains.Annotations;
using Zenject;


namespace Modules.Mediator.Zenject
{
	[PublicAPI]
	public static class DiContainerExtensions
	{
		public static void BindMediator (this DiContainer container)
		{
			BindMediator(container, Array.Empty<Type>());
		}

		public static void BindMediator (this DiContainer container, params object[] markers)
		{
			Type[] markerTypes = markers.Select(static marker => marker.GetType())
			                            .Distinct()
			                            .ToArray();

			BindMediator(container, markerTypes);
		}

		public static void BindMediator (this DiContainer container, params Type[] markers)
		{
			BindHandlers(container, markers);

			container.Bind<IMediator>()
			         .To<Mediator>()
			         .AsSingle()
			         .WithArguments(new ServiceProviderAdapter(container));
		}

		private static void BindHandlers (DiContainer container, Type[] markers)
		{
			Assembly[] assemblies = markers.Select(static marker => marker.Assembly)
			                               .Distinct()
			                               .ToArray();

			foreach ((Type handlerType, Type @interface) in GetHandlers(assemblies))
			{
				container.Bind(@interface)
				         .To(handlerType)
				         .AsTransient();
			}
		}

		private static Dictionary<Type, Type> GetHandlers (params Assembly[] assemblies)
		{
			List<Type> exportedTypes = assemblies.SelectMany(static assembly => assembly.ExportedTypes)
			                                     .Where(static type => type.IsAbstract == false && type.IsInterface == false)
			                                     .ToList();

			Dictionary<Type, Type> handlersMap = new Dictionary<Type, Type>();

			foreach (Type type in exportedTypes)
			{
				if (type.TryGetExactInterface(typeof(IRequestHandler<>), out Type @interface))
				{
					handlersMap[type] = @interface;
					continue;
				}

				if (type.TryGetExactInterface(typeof(IRequestHandler<,>), out @interface))
				{
					handlersMap[type] = @interface;
				}
			}

			return handlersMap;
		}
	}
}
