using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Analytics.AppMetrica;
using Modules.Analytics.Core;
using SeekAndSort.Runtime.Gameplay;
using SeekAndSort.Runtime.LevelManagement;

namespace SeekAndSort.Runtime.Analytics.Events
{
	[UsedImplicitly]
	public class LevelCompletedAnalyticsEvent : AnalyticsEvent
	{
		public LevelCompletedAnalyticsEvent(AnalyticsDispatcher dispatcher)
			: base(dispatcher)
		{
		}

		public void Dispatch(int levelIndex)
		{
			Dictionary<string, object> parameters = new()
			{
				["level_index"] = levelIndex
			};
			
			this.DispatchToAppMetrica("level_completed", parameters);
		}
	}
}