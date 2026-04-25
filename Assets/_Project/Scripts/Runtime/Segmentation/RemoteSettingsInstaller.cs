using Modules.Segmentation.Core.Extensions;
using SeekAndSort.Runtime.Segmentation.SettingsWrapper;
using SeekAndSort.Runtime.Utilities;
using UnityEngine;
using Zenject;

namespace SeekAndSort.Runtime.Segmentation
{
	[CreateAssetMenu(fileName = "Remote Settings Installer",
	                 menuName = ProjectUtils.ProjectName + "/Segmentation/Remote Settings Installer")]
	public class RemoteSettingsInstaller : ScriptableObjectInstaller
	{
		[SerializeField] private LevelSequenceRemoteSettings _levelSequenceSettings;
		[SerializeField] private InterstitialAdsRemoteSettings _interstitialAdsSettings;
		[SerializeField] private BannerAdRemoteSettings _bannerAdSettings;
		
		public override void InstallBindings()
		{
			Container.BindRemoteSettings(_levelSequenceSettings);
			Container.BindRemoteSettings(_interstitialAdsSettings);
			Container.BindRemoteSettings(_bannerAdSettings);
		}
	}
}