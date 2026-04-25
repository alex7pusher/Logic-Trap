using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Mediator;
using SeekAndSort.Runtime.Ads;
using SeekAndSort.Runtime.Mediator.Commands;

namespace SeekAndSort.Runtime.UI
{
	[UsedImplicitly]
	public class WinScreenPresenter
	{
		private readonly IMediator _mediator;
		private readonly GenericInterstitialAd _interstitialAd;

		private WinScreen _screen;

		public WinScreenPresenter(IMediator mediator, GenericInterstitialAd interstitialAd)
		{
			_mediator = mediator;
			_interstitialAd = interstitialAd;
		}

		public void WithScreen(WinScreen screen)
		{
			_screen = screen;
			_screen.OnNextButtonClicked.AddListener(HandleNextClicked);
		}

		private void HandleNextClicked()
		{
			Impl().Forget();
			return;
			
			async UniTaskVoid Impl()
			{
				_screen.SetInteractable(false);
			
				await _interstitialAd.TryShow(AdPlacement.WinScreen, 0.25f);

				_mediator.SendAsync(new PlayLevelCommand()).Forget();
			}
		}

		public async UniTask DisposeAsync()
		{
			_screen.OnNextButtonClicked.RemoveListener(HandleNextClicked);

			await _screen.FadeOutAndDestroy();
		}
	}
}