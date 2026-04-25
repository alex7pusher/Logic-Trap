using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.Common
{
	public class HoldArea : MonoBehaviour, IPointerDownHandler
	{
		[SerializeField] private float _minTimeToHold = 1f;

		private CancellationTokenSource _cancellation;
		
		public event Action OnHoldCompleted; 
		
		void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
		{
			_cancellation?.Cancel();
			_cancellation = new CancellationTokenSource();
			CompleteHold().Forget();
		}

		private async UniTask CompleteHold()
		{
			await UniTask.WaitForSeconds(_minTimeToHold);
			
			if (_cancellation.IsCancellationRequested)
				return;
			
			OnHoldCompleted?.Invoke();
		}
	}
}