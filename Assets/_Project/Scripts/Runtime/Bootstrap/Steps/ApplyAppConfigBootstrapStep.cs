using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Bootstrap.Interfaces;
using SeekAndSort.Runtime.Configs;
using UnityEngine;

namespace SeekAndSort.Runtime.Bootstrap.Steps
{
    [UsedImplicitly]
    public class ApplyAppConfigBootstrapStep : IBootstrapStage
    {
        private readonly AppConfig _appConfig;

        public bool IsCritical { get; }

        public ApplyAppConfigBootstrapStep (AppConfig appConfig)
        {
            _appConfig = appConfig;
        }

        public UniTask Execute (CancellationToken cancellationToken = default)
        {
            Application.backgroundLoadingPriority = _appConfig.BackgroundLoadingPriority;
            Screen.sleepTimeout                   = _appConfig.SleepTimeout;
            Application.targetFrameRate           = _appConfig.TargetFrameRate;
            Input.multiTouchEnabled               = _appConfig.MultiTouchEnabled;

            return UniTask.CompletedTask;
        }
    }
}