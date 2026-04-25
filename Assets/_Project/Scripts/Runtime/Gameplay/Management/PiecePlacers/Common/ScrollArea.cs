using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.Common
{
	public class ScrollArea : MonoBehaviour, IDragHandler
	{
		public event Action<Vector2> OnDragged;
		
		void IDragHandler.OnDrag(PointerEventData eventData)
		{
			OnDragged?.Invoke(eventData.delta);
		}
	}
}