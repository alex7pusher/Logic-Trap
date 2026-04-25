#if ADJUST
using AdjustSdk;
using Modules.Configs;
using SeekAndSort.Runtime.Utilities;
using UnityEngine;

namespace SeekAndSort.Runtime.Configs
{
	[CreateAssetMenu(fileName = "Adjust Config", menuName = ProjectUtils.ConfigPath + "Adjust Config")]
	public class AdjustConfigAsset : Config
	{
		[SerializeField] private string         _appToken;
		[SerializeField] private AdjustLogLevel _logLevel = AdjustLogLevel.Info;
		[SerializeField] private bool           _eventBuffering;
		[SerializeField] private bool           _sendInBackground;


		public string         AppToken         => _appToken;
		public AdjustLogLevel LogLevel         => _logLevel;
		public bool           SendInBackground => _sendInBackground;
	}
}
#endif