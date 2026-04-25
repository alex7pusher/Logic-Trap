using System;
using System.Linq;


namespace Modules.Mediator.Zenject
{
	internal static class TypeExtensions
	{
		internal static bool TryGetExactInterface (this Type type, Type genericInterface, out Type exactInterface)
		{
			exactInterface = null;

			if (type.IsAbstract || type.IsInterface)
			{
				return false;
			}

			exactInterface = type.GetInterfaces()
			                     .Where(static @interface => @interface.IsGenericType)
			                     .FirstOrDefault(@interface => @interface.GetGenericTypeDefinition() == genericInterface);

			return exactInterface != null;
		}
	}
}
