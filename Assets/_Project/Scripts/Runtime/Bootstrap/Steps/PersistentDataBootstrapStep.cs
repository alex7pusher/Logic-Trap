using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Bootstrap.Interfaces;
using SeekAndSort.Runtime.PersistentData;

namespace SeekAndSort.Runtime.Bootstrap.Steps
{
    [UsedImplicitly]
    public class PersistentDataBootstrapStep : IBootstrapStage
    {
        private readonly UserData                  _userData;
        private readonly PersistentDataMonitor _persistentDataMonitor;

        public PersistentDataBootstrapStep (
            UserData userData,
            PersistentDataMonitor persistentDataMonitor)
        {
            _userData             = userData;
            _persistentDataMonitor = persistentDataMonitor;
        }

        public UniTask Execute(CancellationToken cancellationToken = default)
        {
            _userData.TryLoad();

            _userData.IncrementSessionCount();
            
            _persistentDataMonitor.Initialize();

            return UniTask.CompletedTask;
        }
    }
}