using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.ShufflePlacer
{
	public class ShufflingObject : MonoBehaviour, IDragHandler
	{
		[SerializeField] private float _maxShakeOffset = 50;
		
		private Vector3 _startPosition;
		
		private void Awake()
		{
			_startPosition = transform.localPosition;
		}

		public void OnDrag(PointerEventData eventData)
		{
			transform.localPosition += (Vector3)eventData.delta;
			if (Vector3.Distance(_startPosition, transform.localPosition) > _maxShakeOffset)
			{
				transform.localPosition = 
					_startPosition + (transform.localPosition - _startPosition).normalized * _maxShakeOffset;
			}
		}
	}
}