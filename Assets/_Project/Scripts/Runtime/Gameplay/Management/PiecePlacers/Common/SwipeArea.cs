using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.Common
{
	public class SwipeArea : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
	{
		private Vector2 _startTouchPosition;

		public event Action<Vector2> OnSwiped; 
		
		public void OnPointerDown(PointerEventData eventData)
		{
			_startTouchPosition = eventData.position;
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			OnSwiped?.Invoke(eventData.position - _startTouchPosition);
		}
	}
}