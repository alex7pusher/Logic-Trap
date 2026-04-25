using System.Threading;
using AdjustSdk;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Bootstrap.Interfaces;
using SeekAndSort.Runtime.Configs;
using UnityEngine;

namespace SeekAndSort.Runtime.Bootstrap.Steps
{
    [UsedImplicitly]
    public class AdjustBootstrapStep : IBootstrapStage
    {
        private readonly AdjustConfigAsset _configAsset;

        public bool IsCritical { get; }

        public AdjustBootstrapStep (AdjustConfigAsset configAsset)
        {
            _configAsset = configAsset;
        }

        public UniTask Execute (CancellationToken cancellationToken = default)
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            const AdjustEnvironment environment = AdjustEnvironment.Sandbox;
#else
			const AdjustEnvironment environment = AdjustEnvironment.Production;
#endif

            Adjust.InitSdk(ConfigFactory(environment));

            Debug.Log($"Adjust initialized. Environment: {environment}");

            return UniTask.CompletedTask;
        }

        private AdjustConfig ConfigFactory (AdjustEnvironment environment)
        {
            AdjustConfig config = new AdjustConfig(
                _configAsset.AppToken,
                environment
            );

            config.LogLevel = _configAsset.LogLevel;
            config.IsSendingInBackgroundEnabled = _configAsset.SendInBackground;

            // config.setAppSecret(
            //     _configAsset.SecretId,
            //     _configAsset.info1,
            //     _configAsset.info2,
            //     _configAsset.info3,
            //     _configAsset.info4
            // );

            return config;
        }
    }
}