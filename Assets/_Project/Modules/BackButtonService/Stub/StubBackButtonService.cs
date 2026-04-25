using System;
using JetBrains.Annotations;


namespace Modules.BackButtonService.Stub
{
	[UsedImplicitly]
	internal class StubBackButtonService : IBackButtonService
	{
		public bool IsSuspended => default;

		public IDisposable RegisterHandler (Action action, string id = null)
		{
			return new StubHandler();
		}

		public void Dispose () {}
	}
}
