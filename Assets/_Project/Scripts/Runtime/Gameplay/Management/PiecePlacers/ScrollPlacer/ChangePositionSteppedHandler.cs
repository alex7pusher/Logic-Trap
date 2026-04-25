using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.ScrollPlacer
{
	public class ChangePositionSteppedHandler : ScrollHandler
	{
		[SerializeField] private Transform _target;
		[SerializeField] private Vector3[] _points;
		[SerializeField] private float _progressForPositionChange = 0.05f;
		
		private float _lastProgress;
		private float _accumulatedProgress;
		private int _posIndex;
		
		public override void SetProgress(float progress)
		{
			_accumulatedProgress = progress - _lastProgress;

			if (_accumulatedProgress >= _progressForPositionChange)
			{
				_lastProgress = progress;
				_accumulatedProgress = 0;
				
				_target.localPosition = _points[_posIndex];
				
				_posIndex++;
				if (_posIndex >= _points.Length)
					_posIndex = 0;
			}
		}
	}
}