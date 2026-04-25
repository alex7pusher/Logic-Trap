using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Bootstrap.Interfaces;
using Modules.Segmentation.Core;
using SeekAndSort.Runtime.Analytics.Events;
using SeekAndSort.Runtime.PersistentData;
using UnityEngine;

namespace SeekAndSort.Runtime.Bootstrap.Steps
{
	[UsedImplicitly]
	public class SegmentationBootstrapStage : IBootstrapStage, IDisposable
	{
		private readonly ISegmentationInitialization _segmentationInitialization;
		private readonly SegmentationAnalyticsEvent _segmentationAnalyticsEvent;
		private readonly UserData _userData;

		public SegmentationBootstrapStage(
			ISegmentationInitialization initialization,
			SegmentationAnalyticsEvent  segmentationAnalyticsEvent,
			UserData                    userData
		)
		{
			_segmentationInitialization = initialization;
			_segmentationAnalyticsEvent = segmentationAnalyticsEvent;
			_userData = userData;
		}

		public async UniTask Execute(CancellationToken cancellationToken = default)
		{
			_segmentationInitialization.ParticipatedInAbTest += HandleParticipatedInAbTest;

			await _segmentationInitialization.InitializeAsync(
			                                                  _userData.SegmentationData,
			                                                  _userData.SessionCount,
			                                                  cancellationToken
			                                                 );
		}

		private void HandleParticipatedInAbTest(string testId, bool newcomersOnly, char[] segmentIds,
		                                        char   issuedSegmentId)
		{
			string prefix = newcomersOnly ? string.Empty : "+";
			string ids = new string(segmentIds);
			string message = $"{prefix}{ids}_{issuedSegmentId.ToString()}";

			Debug.LogWarning($"Participated in A/B test '{testId}' with segment '{issuedSegmentId.ToString()}'");

			_segmentationAnalyticsEvent.Dispatch(testId, message);
		}

		public void Dispose()
		{
			_segmentationInitialization.ParticipatedInAbTest -= HandleParticipatedInAbTest;
		}
	}
}