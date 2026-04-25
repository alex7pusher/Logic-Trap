using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Modules.Segmentation.Core;
using Modules.Segmentation.Unity.Extensions;
using Newtonsoft.Json.Linq;
using UnityEngine;


namespace Modules.Segmentation.Unity
{
	[UsedImplicitly]
	internal class SegmentationService : IAbTestService
	{
		private readonly IRemoteConfig _remoteConfig;

		private readonly Dictionary<string, AbTest> _abTestsByRemoteKey = new();

		private SegmentationData _segmentationData;

		private int _sessionCount;

		internal SegmentationService (IRemoteConfig remoteConfig)
		{
			_remoteConfig = remoteConfig;
		}

		public void Initialize (SegmentationData segmentationData, int sessionCount)
		{
			_sessionCount     = sessionCount;
			_segmentationData = segmentationData;

			string[] remoteKeys = _remoteConfig.GetKeys();

			IReadOnlyDictionary<string, AbTestConfig> configsMap = GetAbTestConfigs().ToDictionary(static test => test.TestId);

			Dictionary<string, AbTest> abTestsByTestId = new();

			foreach (string remoteKey in remoteKeys)
			{
				if (TryCreateAbTest(remoteKey, configsMap, out AbTest abTest))
				{
					abTestsByTestId.Add(abTest.TestId, abTest);
					_abTestsByRemoteKey.Add(remoteKey, abTest);
				}
			}

			foreach (string testId in configsMap.Keys)
			{
				if (abTestsByTestId.ContainsKey(testId) == false)
				{
					Debug.LogError($"Segments fot A/B Test '{testId}' are missing or invalid");
				}
			}
		}

		private bool TryCreateAbTest (string remoteKey, IReadOnlyDictionary<string, AbTestConfig> configsMap, out AbTest abTest)
		{
			abTest = null;

			JObject jObject;

			try
			{
				string json = _remoteConfig.GetJson(remoteKey);
				jObject = JObject.Parse(json);
			} catch (Exception)
			{
				return false;
			}

			bool hasDefaultSegment = jObject.TryGetDefaultSegment(out SegmentInfo defaultSegment);
			bool hasTestSegments   = jObject.TryGetSegments(out IReadOnlyList<SegmentInfo> segments);

			if (!hasDefaultSegment || !hasTestSegments || !ValidateSegments(remoteKey, segments))
				return false;

			if (configsMap.TryGetValue(segments[0].TestId, out AbTestConfig config) == false)
				return false;

			if (config.SegmentIdsMatch(segments) == false)
				return false;

			abTest = new AbTest(config, remoteKey, defaultSegment, segments);
			return true;
		}

		private static bool ValidateSegments (string remoteKey, IReadOnlyList<SegmentInfo> segments)
		{
			foreach (SegmentInfo segment in segments)
			{
				if (segment.TestId != segments[0].TestId)
				{
					Debug.LogError($"Segment TestId mismatch for remote key '{remoteKey}'. Expected '{segments[0].TestId}' but got '{segment.TestId}'");

					return false;
				}
			}

			return true;
		}

		private IEnumerable<AbTestConfig> GetAbTestConfigs ()
		{
			const string abTestsKey = "ab_tests";

			if (_remoteConfig.HasKey(abTestsKey) == false)
			{
				return Enumerable.Empty<AbTestConfig>();
			}

			string  json    = _remoteConfig.GetJson("ab_tests");
			JObject jObject = JObject.Parse(json);

			IEnumerable<AbTestConfig> configs = jObject.Properties().Select(AbTestConfig.Parse);

			return configs;
		}

		public bool TryGetAbTest (string remoteKey, out AbTest abTest)
		{
			return _abTestsByRemoteKey.TryGetValue(remoteKey, out abTest);
		}

		public bool TryDistributeIntoSegment (AbTest abTest, out char segmentId)
		{
			if (abTest.NewcomersOnly && _sessionCount > 1)
			{
				segmentId = '\0';
				return false;
			}

			segmentId = abTest.GetRandomSegmentId();

			_segmentationData.ParticipateInTest(abTest.TestId, segmentId);

			return true;
		}
	}
}
