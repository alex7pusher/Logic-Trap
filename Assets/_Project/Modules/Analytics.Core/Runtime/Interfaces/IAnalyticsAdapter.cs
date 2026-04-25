using System.Collections.Generic;


namespace Modules.Analytics.Core.Interfaces
{
	public interface IAnalyticsAdapter
	{
		AdapterId Id {get;}

		void Dispatch (string eventId, IReadOnlyDictionary<string, object> args = null);
	}
}
