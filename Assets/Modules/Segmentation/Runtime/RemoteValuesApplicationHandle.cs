namespace Modules.Segmentation.Core
{
	public struct RemoteValuesApplicationHandle
	{
		public string RemoteKey {get;}
		public object Target    {get;}

		internal RemoteValuesApplicationHandle (string remoteKey, object target)
		{
			RemoteKey = remoteKey;
			Target    = target;
		}
	}
}
