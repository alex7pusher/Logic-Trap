using JetBrains.Annotations;
using Zenject;

namespace SeekAndSort.Runtime.Preferences
{
	[UsedImplicitly]
	public class PreferencesServiceInstaller : Installer<PreferencesServiceInstaller>
	{
		public override void InstallBindings ()
		{
			Container.BindInterfacesAndSelfTo<PreferencesService>()
			         .AsSingle();
		}
	}
}
