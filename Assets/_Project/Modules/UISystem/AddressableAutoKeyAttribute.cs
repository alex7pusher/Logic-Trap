using System;


namespace Modules.UISystem
{
	[AttributeUsage(AttributeTargets.Class)]
	public class AddressableAutoKeyAttribute : Attribute
	{
		public string Key {get; private set;}

		public AddressableAutoKeyAttribute (string key)
		{
			Key = key;
		}
	}
}
