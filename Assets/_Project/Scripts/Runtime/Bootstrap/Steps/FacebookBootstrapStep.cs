#if FACEBOOK
using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Facebook.Unity;
using JetBrains.Annotations;
using Modules.Bootstrap.Interfaces;
using UnityEngine;

namespace SeekAndSort.Runtime.Bootstrap.Steps
{
    [UsedImplicitly]
    public class FacebookBootstrapStep : IBootstrapStage
    {
        private UniTaskCompletionSource<InitializationResult> _completionSource;

        public bool IsCritical { get; }

        public async UniTask Execute(CancellationToken cancellationToken = default)
        {
            // TODO SetAdvertiserTrackingEnabled

            switch (await InitializeFacebook())
            {
                case InitializationResult.Success:
                    FB.ActivateApp();
                    Debug.Log("Facebook SDK initialized");
                    break;
                case InitializationResult.Fail:
                    Debug.LogError("Failed to initialize Facebook SDK");
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private async UniTask<InitializationResult> InitializeFacebook()
        {
            _completionSource = new UniTaskCompletionSource<InitializationResult>();

            if (FB.IsInitialized)
            {
                return InitializationResult.Success;
            }

            FB.Init(OnInitialized);

            return await _completionSource.Task;
        }

        private void OnInitialized()
        {
            InitializationResult result = FB.IsInitialized ? InitializationResult.Success : InitializationResult.Fail;

            _completionSource.TrySetResult(result);
        }

        private enum InitializationResult
        {
            Success,
            Fail
        }
    }
}
#endif