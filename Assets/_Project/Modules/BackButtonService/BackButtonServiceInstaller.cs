using JetBrains.Annotations;
using Zenject;


namespace Modules.BackButtonService
{
	[UsedImplicitly]
	public sealed class BackButtonServiceInstaller : Installer<BackButtonServiceInstaller>
	{
		public override void InstallBindings ()
		{
			#if UNITY_ANDROID || UNITY_EDITOR
			Container.BindInterfacesTo<Android.AndroidBackButtonService>().AsSingle();
			#else
			Container.BindInterfacesTo<Stub.StubBackButtonService>().AsSingle();
			#endif
		}
	}
}
