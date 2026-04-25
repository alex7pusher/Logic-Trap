using System;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.BasketBallPlacer
{
	public class TargetBasket : MonoBehaviour
	{
		public event Action OnScored;

		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.TryGetComponent(out Ball ball))
			{
				OnScored?.Invoke();
			}
		}
	}
}