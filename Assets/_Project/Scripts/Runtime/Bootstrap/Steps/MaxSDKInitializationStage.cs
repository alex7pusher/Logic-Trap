using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Ads.Applovin;
using Modules.Bootstrap.Interfaces;

namespace SeekAndSort.Runtime.Bootstrap.Steps
{
	[UsedImplicitly]
	public class MaxSDKInitializationStage : IBootstrapStage
	{
		private readonly MaxSDKInitialization _sdkInitialization;

		public MaxSDKInitializationStage (MaxSDKInitialization sdkInitialization)
		{
			_sdkInitialization = sdkInitialization;
		}

		public async UniTask Execute (CancellationToken cancellationToken = default)
		{
			await _sdkInitialization.Initialize(cancellationToken);
		}
	}
}