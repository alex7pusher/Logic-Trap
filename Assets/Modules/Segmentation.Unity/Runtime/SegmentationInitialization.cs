using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Segmentation.Core;
using Modules.Segmentation.Unity.Extensions;
using Newtonsoft.Json.Linq;
using Zenject;
using Debug = UnityEngine.Debug;


namespace Modules.Segmentation.Unity
{
	[UsedImplicitly]
	internal class SegmentationInitialization : ISegmentationInitialization
	{
		private readonly IRemoteConfig  _remoteConfig;
		private readonly IAbTestService _abTestService;

		private readonly IEnumerable<RemoteValuesApplicationHandle> _valueApplicationHandles;

		public event ParticipatedInAbTestHandler ParticipatedInAbTest;

		#if UNITY_EDITOR || DEVELOPMENT_BUILD
		[Inject] private SegmentationEditorSettings _editorSettings;
		#endif

		internal SegmentationInitialization (
			IRemoteConfig remoteConfig,
			IAbTestService abTestService,
			IEnumerable<RemoteValuesApplicationHandle> valueApplicationHandles
		)
		{
			_remoteConfig            = remoteConfig;
			_valueApplicationHandles = valueApplicationHandles;
			_abTestService           = abTestService;
		}

		// TODO Refactor: this
		public async UniTask InitializeAsync (
			SegmentationData segmentationData,
			int sessionCount,
			CancellationToken cancellationToken = default
		)
		{
			#if UNITY_EDITOR || DEVELOPMENT_BUILD
			if (_editorSettings.ForceFallbackSettings)
			{
				Debug.LogWarning("Segmentation: 'Force Fallback Settings' enabled, remote values ignored.");
				return;
			}
			#endif

			await _remoteConfig.InitializeAsync(cancellationToken);
			await _remoteConfig.FetchAsync(cancellationToken);

			_abTestService.Initialize(segmentationData, sessionCount);

			foreach (RemoteValuesApplicationHandle handle in _valueApplicationHandles)
			{
				if (_abTestService.TryGetAbTest(handle.RemoteKey, out AbTest abTest))
				{
					if (segmentationData.IsParticipating(abTest.TestId, out char segmentId) && abTest.TryGetSegment(segmentId, out SegmentInfo segment))
					{
						handle.Target.ApplyJson(segment.Json);
						continue;
					}

					if (_abTestService.TryDistributeIntoSegment(abTest, out segmentId))
					{
						ParticipatedInAbTest?.Invoke(abTest.TestId, abTest.NewcomersOnly, abTest.SegmentIds, segmentId);
						handle.Target.ApplyJson(abTest.GetSegment(segmentId).Json);
						continue;
					}
				}

				string json = _remoteConfig.GetJson(handle.RemoteKey);

				json = JObject.Parse(json).TryGetDefaultSegment(out SegmentInfo defaultSegment)
					? defaultSegment.Json
					: json;

				handle.Target.ApplyJson(json);
			}
		}
	}
}
