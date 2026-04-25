using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.LevelFinishProcessors
{
	public class ShowObjectProcessor : LevelFinishProcessor
	{
		[SerializeField] private Transform _target;
		[SerializeField] private SpriteRenderer _targetRenderer;
		[SerializeField] private Transform _targetPosition;
		[SerializeField] private Vector3 _finishScale = Vector3.one;
		[SerializeField] private float _duration = 0.3f;
		[SerializeField] private Ease _ease = Ease.InCubic;
		
		public override async UniTask ProcessLevelFinish()
		{
			await UniTask.WaitForSeconds(0.5f);
			_target.transform.position = _targetPosition.position;
			_target.gameObject.SetActive(true);
			_targetRenderer.DOColor(Color.white, _duration);
			_target.DOScale(_finishScale, _duration).SetEase(_ease);

			await UniTask.WaitForSeconds(_postDelay);
		}
	}
}