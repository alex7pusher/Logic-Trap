using System;

namespace SeekAndSort.Runtime.SettingsMenu.Presenters
{
	public interface ISettingsPagePresenter : IDisposable
	{
		event Action<ISettingsPagePresenter> Closed;
	}
}
