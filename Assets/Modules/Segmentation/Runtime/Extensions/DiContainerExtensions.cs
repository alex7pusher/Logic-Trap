using Zenject;


namespace Modules.Segmentation.Core.Extensions
{
	public static class DiContainerExtensions
	{
		public static void BindRemoteSettings (this DiContainer container, IRemoteSettingsWrapper wrapper)
		{
			string remoteKey = wrapper.RemoteKey;
			object settings  = wrapper.Settings.DeepCopy();

			container.BindInstance(new RemoteValuesApplicationHandle(remoteKey, settings))
			         .AsTransient();

			container.BindInterfacesAndSelfTo(settings.GetType())
			         .FromInstance(settings)
			         .AsSingle();
		}
	}
}
