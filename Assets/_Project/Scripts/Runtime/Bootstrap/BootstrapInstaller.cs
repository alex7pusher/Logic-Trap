using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Bootstrap;
using Modules.Bootstrap.Interfaces;
using SeekAndSort.Runtime.Bootstrap.Steps;
using Zenject;

namespace SeekAndSort.Runtime.Bootstrap
{
	[UsedImplicitly]
	public class BootstrapInstaller: Installer<BootstrapInstaller>
	{
		public override void InstallBindings ()
		{
			Container.Bind<IBootstrapStage>()
			         .FromMethodMultiple(BootstrapQueueFactory);

			Container.Bind<Bootstrapper>()
			         .AsSingle();
		}

		private static IEnumerable<IBootstrapStage> BootstrapQueueFactory (InjectContext injectContext)
		{
			DiContainer container = injectContext.Container;

			yield return container.Instantiate<ApplyAppConfigBootstrapStep>();
			yield return container.Instantiate<PersistentDataBootstrapStep>();
			yield return container.Instantiate<MaxSDKInitializationStage>();
			yield return container.Instantiate<UnityServicesBootstrapStage>();
			yield return container.Instantiate<AppMetricaBootstrapStep>();
			yield return container.Instantiate<SegmentationBootstrapStage>();
			yield return container.Instantiate<FacebookBootstrapStep>();
			yield return container.Instantiate<AdjustBootstrapStep>();
		}
	}
}