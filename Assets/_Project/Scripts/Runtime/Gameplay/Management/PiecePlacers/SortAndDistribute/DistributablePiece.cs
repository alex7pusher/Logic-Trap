using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.SortAndDistribute
{
	public class DistributablePiece : MonoBehaviour,
	                                  IPointerDownHandler,
	                                  IDragHandler,
	                                  IPointerUpHandler
	{
		private Camera _gameplayCamera;
		private Vector3 _pointerDownPosOffset;
		private Collider2D _collider2D;

		public Collider2D Collider2D
		{
			get 
			{
				if (_collider2D == null)
					_collider2D = GetComponentInChildren<Collider2D>();
				return _collider2D;
			}
		}

		public event Action<DistributablePiece> OnPiecePlaced;
		public event Action OnPointerClicked;

		public void SetGameplayCamera(Camera gameplayCamera)
		{
			_gameplayCamera = gameplayCamera;
		}
		
		public void OnPointerDown(PointerEventData eventData)
		{
			transform.DOScale(Vector3.one, 0.25f).SetLink(gameObject);
            
			Vector2 mousePosition = _gameplayCamera.ScreenToWorldPoint(Input.mousePosition);
			_pointerDownPosOffset = transform.position - new Vector3(mousePosition.x,  mousePosition.y, 0);
			
			OnPointerClicked?.Invoke();
		}

		public void OnDrag(PointerEventData eventData)
		{
			Vector2 mousePosition = _gameplayCamera.ScreenToWorldPoint(Input.mousePosition);
			transform.position = new Vector3(mousePosition.x,  mousePosition.y, 0) + _pointerDownPosOffset;
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			OnPiecePlaced?.Invoke(this);
		}
	}
}