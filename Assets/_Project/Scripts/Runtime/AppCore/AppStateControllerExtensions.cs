using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.AppCore.Interfaces;
using SeekAndSort.Runtime.AppCore.States;

namespace SeekAndSort.Runtime.AppCore
{
	[PublicAPI]
	public static class AppStateControllerExtensions
	{
		public static void GoToLoading (this IAppStateController controller)
		{
			controller.FireAsync(AppCoreStateTrigger.Loading);
		}

		public static void GoToLobby (this IAppStateController controller)
		{
			controller.FireAsync(AppCoreStateTrigger.Lobby);
		}

		public static async UniTask GoToGameplay (this IAppStateController controller, CancellationToken cancellationToken = default)
		{
			await controller.FireAsync(AppCoreStateTrigger.Gameplay, cancellationToken);
		}

		public static async UniTask GoToLevelResult (this IAppStateController controller, LevelResultPayload payload)
		{
			await controller.FireAsync(AppCoreStateTrigger.LevelResult, payload);
		}
	}
}
