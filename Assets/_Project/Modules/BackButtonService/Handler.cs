using System;


namespace Modules.BackButtonService
{
	internal class Handler : IDisposable
	{
		private readonly Action          _action;
		private readonly Action<Handler> _unregister;
		private readonly string          _id;

		public Handler (Action action, Action<Handler> unregister, string id)
		{
			_unregister = unregister;
			_action     = action;
			_id         = id;
		}

		public void Handle ()
		{
			_action.Invoke();
		}

		public void Dispose ()
		{
			try
			{
				_unregister.Invoke(this);
			} catch (InvalidOperationException e)
			{
				if (string.IsNullOrEmpty(_id))
					throw new InvalidOperationException("Failed to unregister handler.", e);

				throw new InvalidOperationException($"Failed to unregister handler with ID: {_id}.", e);
			}
		}
	}
}
