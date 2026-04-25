using System;
using Modules.Segmentation.Core;
using SeekAndSort.Runtime.LevelManagement;

namespace SeekAndSort.Runtime.Segmentation.SettingsWrapper
{
	[Serializable]
	public class LevelSequenceRemoteSettings : RemoteSettingsWrapper<LevelSequenceSettings>
	{
		public override string RemoteKey => "level_sequence";
	}
}