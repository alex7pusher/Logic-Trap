using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.FlowerShelfPlacer
{
	public class FlowerPiece : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
	{
		[SerializeField] private int _flowerType;
		[SerializeField] private SpriteRenderer _spriteRenderer;
		[SerializeField] private Collider2D _collider;
		[SerializeField] private Sprite _bouquetSprite;

		private Camera _gameplayCamera;
		private bool _isDragging;
		private Vector3 _originalScale;
		private int _originalSortingOrder;
		private Vector3 _pointerDownPosOffset;

		public int FlowerType => _flowerType;
		public FlowerSlot CurrentSlot { get; private set; }

		public Sprite BouquetSprite => _bouquetSprite;
		public SpriteRenderer SpriteRenderer => _spriteRenderer;

		public event Action<FlowerPiece, Vector3> OnFlowerDragEnd;

		public void OnDrag(PointerEventData eventData)
		{
			if (!_isDragging || _gameplayCamera == null)
			{
				return;
			}

			Vector2 mousePosition = _gameplayCamera.ScreenToWorldPoint(Input.mousePosition);
			transform.position = new Vector3(mousePosition.x, mousePosition.y, 0) + _pointerDownPosOffset;
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (_gameplayCamera == null)
			{
				return;
			}

			_isDragging = true;
			
			transform.DOScale(_originalScale * 1.2f, 0.2f);
			
			if (_spriteRenderer != null)
			{
				_spriteRenderer.sortingOrder = 100;
			}

			Vector2 mousePosition = _gameplayCamera.ScreenToWorldPoint(Input.mousePosition);
			_pointerDownPosOffset = transform.position - new Vector3(mousePosition.x, mousePosition.y, 0);
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			if (!_isDragging)
			{
				return;
			}

			_isDragging = false;
			
			transform.DOScale(_originalScale, 0.2f);
			
			if (_spriteRenderer != null)
			{
				_spriteRenderer.sortingOrder = _originalSortingOrder;
			}

			Vector3 worldPosition = transform.position;
			OnFlowerDragEnd?.Invoke(this, worldPosition);
		}

		public void Initialize()
		{
			_originalScale = transform.localScale;

			if (_spriteRenderer != null)
			{
				_originalSortingOrder = _spriteRenderer.sortingOrder;
			}
		}

		public void UpdateOriginalScale()
		{
			_originalScale = transform.localScale;
		}

		public void SetCamera(Camera gameplayCamera)
		{
			_gameplayCamera = gameplayCamera;
		}

		public void SetSlot(FlowerSlot slot)
		{
			CurrentSlot = slot;
		}

		public async UniTask ReturnToSlot()
		{
			if (CurrentSlot != null)
			{
				await transform.DOLocalMove(Vector3.zero, 0.3f).SetEase(Ease.OutBack).AsyncWaitForCompletion();
			}
		}

		public async UniTask Hide()
		{
			await transform.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InBack).AsyncWaitForCompletion();
			gameObject.SetActive(false);
		}
	}
}