using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.LevelFinishProcessors
{
	public class MoveObjectProcessor : LevelFinishProcessor
	{
		[SerializeField] private Transform _target;
		[SerializeField] private Vector3 _offset;
		[SerializeField] private float _duration;
		[SerializeField] private Ease _ease;
		
		public override async UniTask ProcessLevelFinish()
		{
			TweenerCore<Vector3, Vector3, VectorOptions> moveAnim 
				= _target.DOLocalMove(_target.localPosition + _offset, _duration)
				         .SetEase(_ease);

			if (_waitForCompletion)
			{
				await moveAnim.AsyncWaitForCompletion();
				await UniTask.WaitForSeconds(_postDelay);
			}
		}
	}
}