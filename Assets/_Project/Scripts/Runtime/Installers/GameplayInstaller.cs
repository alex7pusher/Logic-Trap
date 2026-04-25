using JetBrains.Annotations;
using SeekAndSort.Runtime.Gameplay.Management;
using SeekAndSort.Runtime.Gameplay.UI;
using Zenject;

namespace SeekAndSort.Runtime.Installers
{
	[UsedImplicitly]
	public class GameplayInstaller : Installer<GameplayInstaller>
	{
		// public override void InstallBindings()
		// {
		//     Container.Bind<GameplayController>()
		//              .AsSingle();
		//     
		//     Container.BindIFactory<GameplayUIController>()
		//              .AsSingle();
		//     
		//     Container.Bind<GameplayRootFactory>()
		//              .AsSingle();
		// }
        
		public override void InstallBindings()
		{
			Container.BindIFactory<GameplayController>()
			         .FromSubContainerResolve()
			         .ByMethod(InstallEntities)
			         .AsSingle()
			         .NonLazy();
		}

		private void InstallEntities(DiContainer subContainer)
		{
			subContainer.Bind<GameplayController>()
			            .AsSingle();
            
			subContainer.BindIFactory<GameplayUIController>()
			            .AsSingle();

			subContainer.Bind<GameplayFactory>()
			            .AsSingle();
            
			subContainer.Bind<GameplayRootFactory>()
			            .AsSingle();

			subContainer.Bind<LevelProgressChecker>()
						.AsSingle();
		}
	}
}