namespace Modules.Segmentation.Core
{
	public interface IRemoteSettingsWrapper
	{
		string RemoteKey {get;}

		object Settings {get;}
	}
}
