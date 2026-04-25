// using JetBrains.Annotations;
// using Modules.Analytics.Core;
//
// namespace SeekAndSort.Runtime.Analytics.Events.Hints
// {
// 	[UsedImplicitly]
// 	public class HintScreenOpenedAnalyticsEvent : AnalyticsEvent
// 	{
// 		public override string Name => "hint_screen_opened";
//
// 		public void Send(string levelId, int currentHintIndex)
// 		{
// 			AnalyticsEventArgs args = new AnalyticsEventArgs()
// 				.Add("level_id", levelId)
// 				.Add("current_hint_index", currentHintIndex);
//
// 			SendAsync(args);
// 		}
// 	}
// }