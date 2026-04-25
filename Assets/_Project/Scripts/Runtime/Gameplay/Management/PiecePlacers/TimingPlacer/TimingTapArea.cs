using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.TimingPlacer
{
	public class TimingTapArea : MonoBehaviour, IPointerDownHandler
	{
		public event Action OnClicked; 

		public void OnPointerDown(PointerEventData eventData)
		{
			OnClicked?.Invoke();
		}
	}
}