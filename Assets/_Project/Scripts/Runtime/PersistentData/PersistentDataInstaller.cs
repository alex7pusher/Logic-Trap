using JetBrains.Annotations;
using Zenject;

namespace SeekAndSort.Runtime.PersistentData
{
	[UsedImplicitly]
	public class PersistentDataInstaller : Installer<PersistentDataInstaller>
	{
		public override void InstallBindings ()
		{
			Container.Bind<UserData>()
			         .AsSingle();
			
			Container.Bind<PersistentDataMonitor>()
			         .AsSingle();
		}
	}
}