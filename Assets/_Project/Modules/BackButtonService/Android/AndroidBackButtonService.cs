using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using Zenject;


namespace Modules.BackButtonService.Android
{
	[PublicAPI]
	internal class AndroidBackButtonService : IBackButtonService, ITickable
	{
		private readonly Stack<Handler> _handlers = new Stack<Handler>();

		public bool IsSuspended {get; private set;}

		public IDisposable RegisterHandler (Action action, string id = null)
		{
			Handler handler = new Handler(action, UnregisterHandler, id);

			_handlers.Push(handler);

			return handler;
		}

		private void UnregisterHandler (Handler handler)
		{
			if (_handlers.TryPeek(out Handler peeked) == false)
				return;

			if (peeked == handler)
				_handlers.Pop();
		}

		public void Suspend ()
		{
			IsSuspended = true;
		}

		public void Resume ()
		{
			IsSuspended = false;
		}

		public void Tick ()
		{
			if (IsSuspended)
				return;

			if (Input.GetKeyDown(KeyCode.Escape) == false)
				return;

			if (_handlers.TryPeek(out Handler handler))
				handler.Handle();
		}

		public void Dispose ()
		{
			while (_handlers.TryPop(out Handler handler))
				handler.Dispose();
		}
	}
}
