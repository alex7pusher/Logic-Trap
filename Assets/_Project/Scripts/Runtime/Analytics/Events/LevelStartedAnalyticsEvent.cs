using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Analytics.AppMetrica;
using Modules.Analytics.Core;

namespace SeekAndSort.Runtime.Analytics.Events
{
	[UsedImplicitly]
	public class LevelStartedAnalyticsEvent : AnalyticsEvent
	{
		public LevelStartedAnalyticsEvent(AnalyticsDispatcher dispatcher) : base(dispatcher)
		{
		}

		public void Dispatch(int levelIndex)
		{
			Dictionary<string, object> parameters = new()
			{
				["level_index"] = levelIndex
			};
			
			this.DispatchToAppMetrica("level_started", parameters);
		}
	}
}