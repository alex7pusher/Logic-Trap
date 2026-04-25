// ReSharper disable AccessToStaticMemberViaDerivedType

using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;


namespace Modules.Ads.Applovin
{
	[UsedImplicitly]
	public sealed class MaxSDKInitialization
	{
		private readonly ServiceSettings _settings;

		private UniTaskCompletionSource _initializationComplete;

		internal MaxSDKInitialization (ServiceSettings settings)
		{
			_settings = settings;
		}

		public async UniTask Initialize (CancellationToken cancellationToken = default)
		{
			#if UNITY_EDITOR
			if (_settings.SuspendAdsInEditor) return;
			#endif
			if (MaxSdk.IsInitialized())
			{
				return;
			}

			MaxSdkCallbacks.OnSdkInitializedEvent += MaxSdkCallbacksOnOnSdkInitializedEvent;

			MaxSdk.InitializeSdk();

			_initializationComplete = new UniTaskCompletionSource();

			await _initializationComplete.Task;
			_initializationComplete = null;
		}

		private void MaxSdkCallbacksOnOnSdkInitializedEvent (MaxSdkBase.SdkConfiguration configuration)
		{
			MaxSdkCallbacks.OnSdkInitializedEvent -= MaxSdkCallbacksOnOnSdkInitializedEvent;

			_initializationComplete.TrySetResult();
		}
	}
}
