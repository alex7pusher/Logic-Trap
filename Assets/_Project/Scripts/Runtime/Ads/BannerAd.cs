using JetBrains.Annotations;
using Modules.Ads.Abstractions;
using SeekAndSort.Runtime.Ads.Settings;
using SeekAndSort.Runtime.PersistentData;

namespace SeekAndSort.Runtime.Ads
{
	[UsedImplicitly]
	public class BannerAd
	{
		private readonly IBannerAd        _bannerAd;
		private readonly BannerAdSettings _settings;
		private readonly UserData         _userData;
		private readonly AdsLogger        _logger;

		public bool IsShowing { get; private set;}

		public BannerAd (
			IBannerAd bannerAd,
			BannerAdSettings settings,
			UserData userData,
			AdsLogger logger
		)
		{
			_bannerAd     = bannerAd;
			_settings     = settings;
			_userData     = userData;
			_logger       = logger;
		}

		public bool TryShow ()
		{
			if (!_settings.FeatureEnabled)
			{
				_logger.Log("Banner ad feature is disabled");
				return IsShowing = false;
			}

			if (_userData.CurrentLevelIndex < _settings.StartAfterLevels)
			{
				_logger.Log(
					$"Banner ads level count is not reached. {_userData.CurrentLevelIndex.ToString()}/{_settings.StartAfterLevels.ToString()}");
				return IsShowing = false;
			}

			_bannerAd.Show();
			return IsShowing = true;
		}

		public void Hide ()
		{
			_bannerAd.Hide();
			IsShowing = false;
		}

		private void HandleNoAdsPurchased ()
		{
			_logger.LogWarning("Banner disabled due to No Ads purchase");

			Hide();
		}
	}
}
