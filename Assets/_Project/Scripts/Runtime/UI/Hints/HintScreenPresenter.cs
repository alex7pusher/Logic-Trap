using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using PieceOfArt.Runtime.Ads;
using SeekAndSort.Runtime.Gameplay.Hints;
using UnityEngine;

namespace SeekAndSort.Runtime.UI.Hints
{
	[UsedImplicitly]
	public class HintScreenPresenter : IDisposable
	{
		private readonly HintSystem _hintSystem;
		private readonly RewardedAd _rewardedAd;
		
		private HintScreen _screen;
		private CancellationTokenSource _cts;

		public HintScreenPresenter(HintSystem hintSystem, RewardedAd rewardedAd)
		{
			_hintSystem = hintSystem;
			_rewardedAd = rewardedAd;
		}

		public void WithScreen(HintScreen screen)
		{
			_screen = screen;
			_cts = new CancellationTokenSource();

			_screen.CloseButtonClicked.AddListener(HandleCloseClicked);
			_screen.UpgradeHintButtonClicked.AddListener(HandleUpgradeClicked);

			_hintSystem.OnHintUnlocked += HandleHintUnlocked;
			_hintSystem.OnAllHintsUnlocked += HandleAllHintsUnlocked;
			
			_rewardedAd.OnLoaded += UpdateUpgradeButton;

			UpdateUI();
		}

		private void UpdateUI()
		{
			Sprite currentHintSprite = _hintSystem.GetCurrentHintSprite();
			_screen.SetHintSprite(currentHintSprite);
			UpdateUpgradeButton();
		}

		private void UpdateUpgradeButton()
		{
			bool canUnlockNext = _hintSystem.CanUnlockNextHint();
			_screen.SetUpgradeButtonVisible(canUnlockNext);
			
			bool isAdReady = _hintSystem.IsRewardedAdReady();
			_screen.SetUpgradeButtonInteractable(isAdReady);
		}

		private void HandleCloseClicked()
		{
			CloseScreen().Forget();
		}

		private void HandleUpgradeClicked()
		{
			UnlockNextHint().Forget();
		}

		private async UniTaskVoid UnlockNextHint()
		{
			_screen.SetInteractable(false);

			try
			{
				bool success = await _hintSystem.TryUnlockNextHint(_cts.Token);

				if (!success)
				{
					Debug.LogWarning("HintScreenPresenter: Failed to unlock next hint");
				}
			}
			catch (Exception e)
			{
				Debug.LogError($"HintScreenPresenter: Error unlocking hint: {e}");
			}
			finally
			{
				if (_screen != null)
				{
					_screen.SetInteractable(true);
				}
			}
		}

		private void HandleHintUnlocked()
		{
			UpdateUI();
		}

		private void HandleAllHintsUnlocked()
		{
			UpdateUI();
		}

		private async UniTaskVoid CloseScreen()
		{
			if (_screen != null)
			{
				await _screen.FadeOutAndDestroy();
			}
		}

		public void Dispose()
		{
			_screen.CloseButtonClicked.RemoveListener(HandleCloseClicked);
			_screen.UpgradeHintButtonClicked.RemoveListener(HandleUpgradeClicked);
			
			
			_hintSystem.OnHintUnlocked -= HandleHintUnlocked;
			_hintSystem.OnAllHintsUnlocked -= HandleAllHintsUnlocked;
			
			_rewardedAd.OnLoaded -= UpdateUpgradeButton;

			_cts?.Cancel();
			_cts?.Dispose();
		}
	}
}