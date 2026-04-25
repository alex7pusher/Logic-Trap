// using JetBrains.Annotations;
// using Modules.Analytics.Core;
//
// namespace SeekAndSort.Runtime.Analytics.Events.Hints
// {
// 	[UsedImplicitly]
// 	public class HintUnlockedAnalyticsEvent : AnalyticsEvent
// 	{
// 		public override string Name => "hint_unlocked";
//
// 		public void Send(string levelId, int hintIndex)
// 		{
// 			AnalyticsEventArgs args = new AnalyticsEventArgs()
// 				.Add("level_id", levelId)
// 				.Add("hint_index", hintIndex);
//
// 			SendAsync(args);
// 		}
// 	}
// }