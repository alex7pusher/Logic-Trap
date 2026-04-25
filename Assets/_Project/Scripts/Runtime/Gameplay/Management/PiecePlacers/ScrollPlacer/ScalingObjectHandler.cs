using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.ScrollPlacer
{
	public class ScalingObjectHandler : ScrollHandler
	{
		[SerializeField] private Transform _targetTransform;
		[SerializeField] private Vector3 _startScale;
		[SerializeField] private Vector3 _finalScale;

		public override void SetProgress(float progress)
		{
			Vector3 scale = Vector3.Lerp(_startScale, _finalScale, progress);
			_targetTransform.localScale = scale;
		}
	}
}