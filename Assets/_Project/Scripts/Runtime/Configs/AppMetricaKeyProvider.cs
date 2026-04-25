using JetBrains.Annotations;
using Modules.Configs;
using SeekAndSort.Runtime.Utilities;
using UnityEngine;

namespace SeekAndSort.Runtime.Configs
{
	[PublicAPI]
	[CreateAssetMenu(fileName = "AppMetrica Key Provider", menuName = ProjectUtils.ConfigPath + "AppMetrica Key Provider")]
	public class AppMetricaKeyProvider : Config
	{
		[SerializeField] private string _apiKey;

		public string APIKey => _apiKey;
	}
}