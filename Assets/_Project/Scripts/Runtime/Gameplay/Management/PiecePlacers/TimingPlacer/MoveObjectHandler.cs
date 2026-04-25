using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.TimingPlacer
{
	public class MoveObjectHandler : TimingHandler
	{
		[SerializeField] private Transform _targetTransform;
		[SerializeField] private Vector3 _startPosition;
		[SerializeField] private Vector3 _finalPosition;
		
		public override void SetProgress(float progress)
		{
			_targetTransform.localPosition = Vector3.Lerp(_startPosition, _finalPosition, progress);
		}
	}
}