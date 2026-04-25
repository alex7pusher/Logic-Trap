using System;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Bootstrap;

namespace SeekAndSort.Runtime.UI
{
    [UsedImplicitly]
    public class LoadingScreenController : IDisposable
    {
        private readonly Bootstrapper _bootstrapper;

        private LoadingScreen _loadingScreen;

        public LoadingScreenController (Bootstrapper bootstrapper)
        {
            _bootstrapper = bootstrapper;
        }

        public void Initialize (LoadingScreen loadingScreen)
        {
            _loadingScreen = loadingScreen;

            _loadingScreen.SetLoadingStagesCount(_bootstrapper.StageCount);

            _bootstrapper.StageCompleted += HandleStageCompleted;
        }

        private void HandleStageCompleted (StageEventArgs args)
        {
            _loadingScreen.SetStageIndex(args.StageIndex);
        }

        public async UniTask HideAsync ()
        {
            await _loadingScreen.FadeOutAndDestroy();

            _loadingScreen = null;
        }

        public void Dispose ()
        {
            _bootstrapper.StageCompleted -= HandleStageCompleted;
        }
    }
}