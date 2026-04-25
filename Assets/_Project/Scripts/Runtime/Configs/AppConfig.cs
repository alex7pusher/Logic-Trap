using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;
using Modules.Configs;
using SeekAndSort.Runtime.Utilities;
using UnityEngine;

namespace SeekAndSort.Runtime.Configs
{
	[PublicAPI]
	[CreateAssetMenu(fileName = "App Config", menuName = ProjectUtils.ConfigPath + "App Config")]
	public class AppConfig : Config
	{
		[SerializeField] private ThreadPriority       _backgroundLoadingPriority = ThreadPriority.Normal;
		[SerializeField] private FrameRate            _targetFrameRate           = FrameRate.PlatformDefault;
		[SerializeField] private SleepTimeoutInternal _sleepTimeout              = SleepTimeoutInternal.NeverSleep;
		[SerializeField] private bool                 _multiTouchEnabled;

		public int            TargetFrameRate           => (int)_targetFrameRate;
		public int            SleepTimeout              => (int)_sleepTimeout;
		public bool           MultiTouchEnabled         => _multiTouchEnabled;
		public ThreadPriority BackgroundLoadingPriority => _backgroundLoadingPriority;

		[SuppressMessage("ReSharper", "UnusedMember.Local")]
		private enum FrameRate
		{
			PlatformDefault = -1,
			_30             = 30,
			_60             = 60,
			_90             = 90,
			_120            = 120
		}

		[SuppressMessage("ReSharper", "UnusedMember.Local")]
		private enum SleepTimeoutInternal
		{
			NeverSleep    = UnityEngine.SleepTimeout.NeverSleep,
			SystemSetting = UnityEngine.SleepTimeout.SystemSetting
		}
	}
}