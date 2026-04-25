using DG.Tweening;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.SwipeAndPlacePlacer
{
	public class SwipingObject : MonoBehaviour
	{
		[SerializeField] private Transform _targetTransform;
		[SerializeField] private Vector3 _topPosition;
		[SerializeField] private Vector3 _bottomPosition;

		private Sequence _swipeSequence;

		public Transform TargetTransform => _targetTransform;
		
		public void Swipe(bool isUp)
		{
			_swipeSequence?.Kill();
			_swipeSequence = DOTween.Sequence();
			
			Vector3 position = isUp ? _topPosition : _bottomPosition;
			_swipeSequence.Append(transform.DOLocalMove(position, 0.3f).SetEase(Ease.OutCubic));
		}
	}
}