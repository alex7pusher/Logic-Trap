using System;
using JetBrains.Annotations;


namespace Modules.ApplicationStatusMonitor
{
	[PublicAPI]
	public interface IAppStatusMonitor
	{
		event Action AppPaused;
		event Action AppUnpaused;

		event Action AppFocused;
		event Action AppUnfocused;

		event Action AppQuit;
	}
}
