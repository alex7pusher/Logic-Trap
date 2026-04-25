using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Ads.Abstractions;
using PieceOfArt.Runtime.Ads;
using SeekAndSort.Runtime.Ads;
using SeekAndSort.Runtime.Analytics.Events.Ads;
using SeekAndSort.Runtime.PersistentData;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Hints
{
	/// <summary>
	/// Система управления подсказками
	/// </summary>
	[UsedImplicitly]
	public class HintSystem
	{
		private readonly HintsConfig _hintsConfig;
		private readonly UserData _userData;
		private readonly RewardedAd _rewardedAd;

		private string _currentLevelId;
		private LevelHintData _currentLevelHints;
		private LevelHintProgress _currentProgress;

		public event Action OnHintUnlocked;
		public event Action OnAllHintsUnlocked;

		public HintSystem(HintsConfig hintsConfig, UserData userData, RewardedAd rewardedAd)
		{
			_hintsConfig = hintsConfig;
			_userData = userData;
			_rewardedAd = rewardedAd;
		}

		public void SetCurrentLevel(string levelId)
		{
			_currentLevelId = levelId;
			_currentLevelHints = _hintsConfig.GetHintsForLevel(levelId);
			_currentProgress = _userData.GetHintProgress(levelId);
		}

		public bool HasHintsForCurrentLevel()
		{
			return _currentLevelHints != null && _currentLevelHints.HintsCount > 0;
		}

		public bool HasAnyUnlockedHint()
		{
			return _currentProgress != null && _currentProgress.HasAnyUnlockedHint;
		}

		public int GetCurrentUnlockedHintIndex()
		{
			return _currentProgress?.UnlockedHintIndex ?? -1;
		}

		public Sprite GetCurrentHintSprite()
		{
			int currentIndex = GetCurrentUnlockedHintIndex();
			if (currentIndex < 0 || _currentLevelHints == null)
			{
				return null;
			}

			return _currentLevelHints.GetHintSprite(currentIndex);
		}

		public bool CanUnlockNextHint()
		{
			if (_currentLevelHints == null)
			{
				return false;
			}

			int currentIndex = GetCurrentUnlockedHintIndex();
			int nextIndex = currentIndex + 1;
			
			return nextIndex < _currentLevelHints.HintsCount;
		}

		public async UniTask<bool> TryUnlockNextHint(CancellationToken cancellationToken = default)
		{
			if (!CanUnlockNextHint())
			{
				Debug.LogWarning("HintSystem: Cannot unlock next hint - no more hints available");
				return false;
			}

			bool rewardReceived = await _rewardedAd.TryShow(AdPlacement.HintBooster, AdRewardType.Hint, 0.2f,
			                                                cancellationToken);

			if (!rewardReceived)
			{
				Debug.LogWarning("HintSystem: Rewarded ad was not completed");
				return false;
			}

			int nextIndex = GetCurrentUnlockedHintIndex() + 1;
			_currentProgress.UnlockHint(nextIndex);
			_userData.SaveHintProgress(_currentProgress);

			OnHintUnlocked?.Invoke();

			if (!CanUnlockNextHint())
			{
				OnAllHintsUnlocked?.Invoke();
			}

			return true;
		}

		public int GetTotalHintsCount()
		{
			return _currentLevelHints?.HintsCount ?? 0;
		}

		public int GetUnlockedHintsCount()
		{
			return GetCurrentUnlockedHintIndex() + 1;
		}

		public bool IsRewardedAdReady()
		{
			return _rewardedAd.IsReady;
		}
	}
}