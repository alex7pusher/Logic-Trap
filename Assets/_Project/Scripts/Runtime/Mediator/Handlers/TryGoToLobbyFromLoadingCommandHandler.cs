using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.AppCore.Interfaces;
using Modules.Mediator;
using SeekAndSort.Runtime.AppCore;
using SeekAndSort.Runtime.Mediator.Commands;
using SeekAndSort.Runtime.PersistentData;

namespace SeekAndSort.Runtime.Mediator.Handlers
{
	[UsedImplicitly]
	public class TryGoToLobbyFromLoadingCommandHandler : IRequestHandler<TryGoToLobbyFromLoadingCommand>
	{
		private readonly UserData            _userData;
		private readonly IMediator           _mediator;
		private readonly IAppStateController _appStateController;

		public TryGoToLobbyFromLoadingCommandHandler(UserData userData,
		                                             IMediator mediator,
		                                             IAppStateController appStateController)
		{
			_userData           = userData;
			_mediator           = mediator;
			_appStateController = appStateController;
		}

		public UniTask HandleAsync(TryGoToLobbyFromLoadingCommand request,
		                           CancellationToken cancellationToken = new())
		{
			if (_userData.IsFirstSession)
			{
				_mediator.SendAsync(new PlayLevelCommand(), cancellationToken).Forget();
			}
			else
			{
				_appStateController.GoToLobby();
			}

			return UniTask.CompletedTask;
		}

		public void Dispose()
		{ }
	}
}