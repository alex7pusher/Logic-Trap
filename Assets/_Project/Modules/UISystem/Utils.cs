using System;
using System.Reflection;


namespace Modules.UISystem
{
	public static class Utils
	{
		public static bool TryGetAddressablesAutoKey (MemberInfo memberInfo, out string autoKey)
		{
			Attribute attribute = Attribute.GetCustomAttribute(memberInfo, typeof(AddressableAutoKeyAttribute));

			if (attribute is AddressableAutoKeyAttribute keyAttribute)
			{
				autoKey = keyAttribute.Key;
				return true;
			}

			autoKey = null;
			return false;
		}
	}
}
