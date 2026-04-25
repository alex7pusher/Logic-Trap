using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.LevelFinishProcessors
{
	public class AnimationFinishProcessor : LevelFinishProcessor
	{
		[SerializeField] private Animation[] _finishAnimations;

		public override async UniTask ProcessLevelFinish()
		{
			if (_waitForCompletion)
			{
				await PlayAnimations();
				await UniTask.WaitForSeconds(_postDelay);
			}
			else
			{
				PlayAnimations().Forget();
			}
		}

		private async UniTask PlayAnimations()
		{
			foreach (Animation finishAnimation in _finishAnimations)
			{
				finishAnimation.Play();

				await UniTask.WaitWhile(() => finishAnimation.isPlaying);
			}
		}
	}
}