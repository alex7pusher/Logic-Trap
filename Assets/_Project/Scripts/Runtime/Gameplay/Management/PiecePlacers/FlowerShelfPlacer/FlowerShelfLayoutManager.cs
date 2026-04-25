using System.Collections.Generic;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.FlowerShelfPlacer
{
	public class FlowerShelfLayoutManager : MonoBehaviour
	{
		[SerializeField] private List<FlowerShelf> _shelves;
		[SerializeField] private Camera _gameplayCamera;
		[SerializeField] private int _maxVisibleShelves = 6;
		[SerializeField] private float _shelfMarginHorizontal = 50f; // Отступы полки по бокам экрана
		[SerializeField] private float _shelfMarginBottom = 150f;    // Отступ нижней полки от низа экрана
		[SerializeField] private float _shelfMarginTop = 50f;        // Базовый отступ верхних полок от верха экрана

		[SerializeField]
		private float _flowerHeightAboveShelf = 150f; // Высота цветка над полкой (для учета в верхнем отступе)

		[SerializeField]
		private float _slotAreaMargin = 100f; // Дополнительные отступы для области слотов от краев полки

		[SerializeField] private float _slotSize = 80f;           // Базовый размер слота
		[SerializeField] private float _flowerScaleFactor = 1.1f; // Масштаб цветка относительно слота
		private float _screenHeight;

		private float _screenWidth;
		private float _shelfHeight;
		private float _shelfWidth;

		public float ShelfSpacing { get; private set; }

		public void Initialize()
		{
			Debug.Log("Layout Manager: Initializing layout...");
			CalculateScreenDimensions();
			LayoutShelves();
		}
		
		public void AddAdditionalBottomMargin(float additionalMargin)
		{
			_shelfMarginBottom += additionalMargin;
		}

		public void SetupCamera(Camera gameplayCamera)
		{
			_gameplayCamera = gameplayCamera;
		}

		public float GetBottomShelfY()
		{
			if (_gameplayCamera == null)
			{
				Debug.LogWarning("FlowerShelfLayoutManager: Camera not set, cannot calculate bottom Y");
				return 0f;
			}

			float cameraHeight = 2f * _gameplayCamera.orthographicSize;
			return -(_screenHeight / 2f) + _shelfMarginBottom;
		}

		private void CalculateScreenDimensions()
		{
			// Вычисляем размеры экрана в мировых координатах
			float cameraHeight = 2f * _gameplayCamera.orthographicSize;
			float cameraWidth = cameraHeight * _gameplayCamera.aspect;

			_screenWidth = cameraWidth;
			_screenHeight = cameraHeight;
			
			_shelfWidth = _screenWidth - _shelfMarginHorizontal * 2f;

			// Высота для полок с учетом:
			// - отступа снизу
			// - базового отступа сверху
			// - высоты цветков над верхней полкой
			float totalTopMargin = _shelfMarginTop + _flowerHeightAboveShelf;
			float availableHeight = _screenHeight - _shelfMarginBottom - totalTopMargin;
			_shelfHeight = availableHeight / _maxVisibleShelves;
			ShelfSpacing = _shelfHeight;
		}

		private void LayoutShelves()
		{
			if (_shelves == null || _shelves.Count == 0)
			{
				return;
			}

	 		// Вычисляем Y позицию нижней полки
			float bottomY = -(_screenHeight / 2f) + _shelfMarginBottom;

			Debug.Log($"Screen half height: {_screenHeight / 2f}, Bottom margin: {_shelfMarginBottom}, Bottom Y: {bottomY}");

			for (int i = 0; i < _shelves.Count; i++)
			{
				FlowerShelf shelf = _shelves[i];
				if (shelf == null)
				{
					continue;
				}

				// Позиция полки (снизу вверх)
				float yPosition = bottomY + i * ShelfSpacing;
				shelf.transform.localPosition = new Vector3(0, yPosition, 0);
				
				SpriteRenderer shelfRenderer = shelf.GetComponent<SpriteRenderer>();
				if (shelfRenderer != null && shelfRenderer.drawMode == SpriteDrawMode.Sliced)
				{
					shelfRenderer.size = new Vector2(_shelfWidth / shelf.transform.localScale.x, shelfRenderer.size.y);
				}

				// Распределяем слоты равномерно по ширине
				LayoutSlots(shelf);
			}
		}

		private void LayoutSlots(FlowerShelf shelf)
		{
			List<FlowerSlot> slots = shelf.Slots;
			if (slots == null || slots.Count == 0)
			{
				return;
			}

			int slotCount = slots.Count;

			// Доступная ширина для слотов = ширина полки - отступы полки от экрана - дополнительные отступы области слотов
			float availableWidth = _shelfWidth - _slotAreaMargin * 2f;

			// Расстояние между центрами слотов
			float slotSpacing = slotCount > 1 ? availableWidth / (slotCount - 1) : 0f;

			// Начальная X позиция (левый край)
			float startX = -availableWidth / 2f;

			for (int i = 0; i < slotCount; i++)
			{
				FlowerSlot slot = slots[i];
				if (slot == null)
				{
					continue;
				}
				
				float xPosition = startX + i * slotSpacing;
				
				slot.transform.localPosition =
					new Vector3(xPosition, slot.transform.localPosition.y, slot.transform.localPosition.z);
				
				ScaleSlot(slot);
				
				if (slot.CurrentFlower != null)
				{
					ScaleFlower(slot.CurrentFlower);
					slot.CurrentFlower.UpdateOriginalScale();
				}
			}
		}

		private void ScaleSlot(FlowerSlot slot)
		{
			// Устанавливаем размер слота
			// Можно также настроить визуальный индикатор слота если нужно
			slot.transform.localScale = Vector3.one;
		}

		private void ScaleFlower(FlowerPiece flower)
		{
			// Вычисляем масштаб цветка
			float targetScale = _slotSize * _flowerScaleFactor / 100f; // Делим на 100 для нормализации
			flower.transform.localScale = Vector3.one * targetScale;
		}

		public List<FlowerShelf> GetShelves()
		{
			return _shelves;
		}

#if UNITY_EDITOR
		private void OnValidate()
		{
			// Автоматически собираем полки если не установлены
			if (_shelves == null || _shelves.Count == 0)
			{
				_shelves = new List<FlowerShelf>(GetComponentsInChildren<FlowerShelf>());
			}
		}

		[ContextMenu("Apply Layout (Editor)")]
		private void ApplyLayoutInEditor()
		{
			if (_gameplayCamera == null)
			{
				_gameplayCamera = Camera.main;
			}

			if (_gameplayCamera != null)
			{
				CalculateScreenDimensions();
				LayoutShelves();
				Debug.Log("Layout applied in editor!");
			}
			else
			{
				Debug.LogWarning("Cannot apply layout: Camera not found!");
			}
		}

		private void OnDrawGizmos()
		{
			if (_gameplayCamera == null)
			{
				return;
			}

			// Рисуем границы экрана
			float cameraHeight = 2f * _gameplayCamera.orthographicSize;
			float cameraWidth = cameraHeight * _gameplayCamera.aspect;

			Gizmos.color = Color.yellow;
			Vector3 center = transform.position;
			Gizmos.DrawWireCube(center, new Vector3(cameraWidth, cameraHeight, 0));

			// Рисуем границы полок с учетом высоты цветков
			Gizmos.color = Color.green;
			float totalTopMargin = _shelfMarginTop + _flowerHeightAboveShelf;
			float shelfAreaWidth = cameraWidth - _shelfMarginHorizontal * 2f;
			float shelfAreaHeight = cameraHeight - _shelfMarginBottom - totalTopMargin;
			float shelfAreaCenterY = -(_shelfMarginBottom - totalTopMargin) / 2f;
			Gizmos.DrawWireCube(center + new Vector3(0, shelfAreaCenterY, 0),
			                    new Vector3(shelfAreaWidth, shelfAreaHeight, 0));

			// Рисуем границы области слотов
			Gizmos.color = Color.cyan;
			float slotAreaWidth = shelfAreaWidth - _slotAreaMargin * 2f;
			Gizmos.DrawWireCube(center + new Vector3(0, shelfAreaCenterY, 0),
			                    new Vector3(slotAreaWidth, shelfAreaHeight, 0));

			// Рисуем нижнюю границу с отступом
			Gizmos.color = Color.red;
			float bottomY = -(cameraHeight / 2f) + _shelfMarginBottom;
			Gizmos.DrawLine(
			                transform.position + new Vector3(-cameraWidth / 2f, bottomY, 0),
			                transform.position + new Vector3(cameraWidth / 2f, bottomY, 0)
			               );

			// Рисуем верхнюю границу с учетом цветков
			Gizmos.color = Color.magenta;
			float topY = cameraHeight / 2f - totalTopMargin;
			Gizmos.DrawLine(
			                transform.position + new Vector3(-cameraWidth / 2f, topY, 0),
			                transform.position + new Vector3(cameraWidth / 2f, topY, 0)
			               );
		}
#endif
	}
}