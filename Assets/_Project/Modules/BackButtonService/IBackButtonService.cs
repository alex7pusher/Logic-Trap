using System;
using JetBrains.Annotations;


namespace Modules.BackButtonService
{
	[PublicAPI]
	public interface IBackButtonService : IDisposable
	{
		bool IsSuspended {get;}

		IDisposable RegisterHandler (Action action, string id = null);
	}
}
