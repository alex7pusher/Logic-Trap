#if APPMETRICA
using System.Threading;
using Cysharp.Threading.Tasks;
using Io.AppMetrica;
using JetBrains.Annotations;
using Modules.Bootstrap.Interfaces;
using SeekAndSort.Runtime.Configs;
using SeekAndSort.Runtime.Utilities.PrefValues;
using UnityEngine;

namespace SeekAndSort.Runtime.Bootstrap.Steps
{
	[UsedImplicitly]
	public class AppMetricaBootstrapStep : IBootstrapStage
	{
		private readonly PrefBool _isFirstLaunch = new("is_first_launch", true);

		private readonly AppMetricaKeyProvider _keyProvider;

		public bool IsCritical { get; }

		public AppMetricaBootstrapStep (AppMetricaKeyProvider keyProvider)
		{
			_keyProvider = keyProvider;
		}

		public UniTask Execute (CancellationToken cancellationToken = default)
		{
			AppMetricaConfig config = new AppMetricaConfig(_keyProvider.APIKey) {
				FirstActivationAsUpdate = !_isFirstLaunch,
			};

			AppMetrica.Activate(config);

			Debug.Log($"AppMetrica initialized. First launch: {_isFirstLaunch}");

			_isFirstLaunch.Value = false;

			return UniTask.CompletedTask;
		}
	}
}
#endif