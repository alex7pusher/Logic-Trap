using System;
using JetBrains.Annotations;


namespace Modules.ApplicationEvents
{
	[PublicAPI]
	public interface IAppEventsMonitor
	{
		event Action AppPaused;
		event Action AppUnpaused;

		event Action AppFocused;
		event Action AppUnfocused;

		event Action AppQuit;
	}
}
