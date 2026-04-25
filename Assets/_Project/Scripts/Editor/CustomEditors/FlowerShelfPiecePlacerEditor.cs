using System.Collections.Generic;
using System.Linq;
using SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.FlowerShelfPlacer;
using UnityEditor;
using UnityEngine;
using Random = System.Random;

namespace SeekAndSort.Editor.CustomEditors
{
	[CustomEditor(typeof(FlowerShelfPiecePlacer))]
	public class FlowerShelfPiecePlacerEditor : UnityEditor.Editor
	{
		private float _flowerParentYPosition;
		private SerializedProperty _flowerTypesProperty;
		private SerializedProperty _layoutManagerProperty;
		private SerializedProperty _shelfFallDurationProperty;
		private int _shelvesPerBlock = 3;
		private SerializedProperty _shelvesProperty;

		private void OnEnable()
		{
			_shelvesProperty = serializedObject.FindProperty("_shelves");
			_layoutManagerProperty = serializedObject.FindProperty("_layoutManager");
			_shelfFallDurationProperty = serializedObject.FindProperty("_shelfFallDuration");
			_flowerTypesProperty = serializedObject.FindProperty("_flowerTypes");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();

			FlowerShelfPiecePlacer placer = (FlowerShelfPiecePlacer)target;

			EditorGUILayout.PropertyField(_shelvesProperty);
			EditorGUILayout.PropertyField(_layoutManagerProperty);
			EditorGUILayout.PropertyField(_shelfFallDurationProperty);

			EditorGUILayout.Space(10);
			EditorGUILayout.LabelField("Flower Types Configuration", EditorStyles.boldLabel);
			EditorGUILayout.PropertyField(_flowerTypesProperty);

			serializedObject.ApplyModifiedProperties();

			EditorGUILayout.Space(20);
			EditorGUILayout.LabelField("Editor Tools", EditorStyles.boldLabel);

			if (GUILayout.Button("Fill Shelves", GUILayout.Height(30)))
			{
				FillShelves(placer);
			}

			EditorGUILayout.Space(5);

			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField("Shelves Per Block:", GUILayout.Width(120));
			_shelvesPerBlock = EditorGUILayout.IntField(_shelvesPerBlock, GUILayout.Width(50));
			_shelvesPerBlock = Mathf.Max(1, _shelvesPerBlock); // Минимум 1
			EditorGUILayout.EndHorizontal();

			if (GUILayout.Button("Shuffle Flowers", GUILayout.Height(30)))
			{
				ShuffleFlowers(placer);
			}

			EditorGUILayout.Space(15);

			EditorGUILayout.LabelField("Slot Sprite Management", EditorStyles.boldLabel);

			if (GUILayout.Button("Transfer Slot Sprites to Flowers", GUILayout.Height(30)))
			{
				TransferSlotSpritesToFlowers(placer);
			}

			EditorGUILayout.Space(15);

			EditorGUILayout.LabelField("Adjust Flower Parent Position", EditorStyles.boldLabel);

			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField("Y Position:", GUILayout.Width(80));
			_flowerParentYPosition = EditorGUILayout.FloatField(_flowerParentYPosition, GUILayout.Width(100));

			if (GUILayout.Button("Apply to All", GUILayout.Height(25)))
			{
				AdjustFlowerParentPosition(placer, _flowerParentYPosition);
			}

			EditorGUILayout.EndHorizontal();

			EditorGUILayout.Space(10);

			EditorGUILayout.HelpBox(
			                        "Fill Shelves: Заполняет каждую полку своим типом цветков.\n" +
			                        "Shelves Per Block: Количество полок в одном блоке для перемешивания.\n" +
			                        "Shuffle Flowers: Перемешивает цветки блоками (цветки перемещаются только внутри своего блока).\n" +
			                        "Transfer Slot Sprites to Flowers: Переносит SpriteRenderer из слотов в цветки как child объекты и расширяет коллайдеры.\n" +
			                        "Adjust Flower Parent Position: Устанавливает Y позицию для всех FlowerParent объектов.",
			                        MessageType.Info
			                       );
		}

		private void FillShelves(FlowerShelfPiecePlacer placer)
		{
			if (placer.Shelves == null || placer.Shelves.Count == 0)
			{
				Debug.LogWarning("No shelves found!");
				return;
			}

			if (placer.FlowerTypes == null || placer.FlowerTypes.Types.Count == 0)
			{
				Debug.LogWarning("No flower types configured!");
				return;
			}

			Undo.RegisterCompleteObjectUndo(placer.transform, "Fill Shelves");
			
			ClearAllFlowers(placer);

			int typeIndex = 0;

			foreach (FlowerShelf shelf in placer.Shelves)
			{
				if (shelf == null || shelf.Slots == null)
				{
					continue;
				}

				// Выбираем тип цветка для этой полки
				FlowerTypeConfig flowerType = placer.FlowerTypes.Types[typeIndex % placer.FlowerTypes.TypesCount];
				typeIndex++;
				
				foreach (FlowerSlot slot in shelf.Slots)
				{
					if (slot == null)
					{
						continue;
					}

					CreateFlowerInSlot(slot, flowerType);
				}
			}

			EditorUtility.SetDirty(placer);
			Debug.Log($"Filled {placer.Shelves.Count} shelves with flowers!");
		}

		private void ShuffleFlowers(FlowerShelfPiecePlacer placer)
		{
			if (placer.Shelves == null || placer.Shelves.Count == 0)
			{
				Debug.LogWarning("No shelves found!");
				return;
			}

			Undo.RegisterCompleteObjectUndo(placer.transform, "Shuffle Flowers");

			int totalShuffled = 0;
			Random random = new();

			for (int blockIndex = 0; blockIndex < placer.Shelves.Count; blockIndex += _shelvesPerBlock)
			{
				// Определяем размер текущего блока (может быть меньше для последнего блока)
				int currentBlockSize = Mathf.Min(_shelvesPerBlock, placer.Shelves.Count - blockIndex);
				List<FlowerShelf> shelvesInBlock = placer.Shelves.GetRange(blockIndex, currentBlockSize);

				Debug.Log($"Processing block {blockIndex / _shelvesPerBlock + 1}: shelves {blockIndex}-{blockIndex + currentBlockSize - 1}");

				// Собираем цветки и слоты только из этого блока полок
				List<FlowerPiece> blockFlowers = new();
				List<FlowerSlot> blockSlots = new();

				foreach (FlowerShelf shelf in shelvesInBlock)
				{
					if (shelf == null || shelf.Slots == null)
					{
						continue;
					}

					foreach (FlowerSlot slot in shelf.Slots)
					{
						if (slot == null)
						{
							continue;
						}

						blockSlots.Add(slot);

						FlowerPiece flower = slot.GetComponentInChildren<FlowerPiece>();
						if (flower != null)
						{
							blockFlowers.Add(flower);
						}
					}
				}

				if (blockFlowers.Count == 0)
				{
					Debug.LogWarning($"No flowers found in block {blockIndex / _shelvesPerBlock + 1}");
					continue;
				}

				Debug.Log($"Found {blockFlowers.Count} flowers in block {blockIndex / _shelvesPerBlock + 1}");

				List<FlowerData> flowerDataList = blockFlowers.Select(f => new FlowerData
				{
					FlowerType = f.FlowerType,
					FlowerSprite = f.SpriteRenderer != null ? f.SpriteRenderer.sprite : null,
					BouquetSprite = f.BouquetSprite
				}).ToList();

				foreach (FlowerPiece flower in blockFlowers)
				{
					DestroyImmediate(flower.gameObject);
				}

				flowerDataList = flowerDataList.OrderBy(x => random.Next()).ToList();

				for (int i = 0; i < Mathf.Min(flowerDataList.Count, blockSlots.Count); i++)
				{
					CreateFlowerInSlot(blockSlots[i], flowerDataList[i]);
				}

				totalShuffled += flowerDataList.Count;
				Debug.Log($"Shuffled {flowerDataList.Count} flowers in block {blockIndex / _shelvesPerBlock + 1}");
			}

			EditorUtility.SetDirty(placer);
			Debug.Log($"Total shuffled: {totalShuffled} flowers across {placer.Shelves.Count} shelves in blocks of {_shelvesPerBlock}!");
		}

		private void ClearAllFlowers(FlowerShelfPiecePlacer placer)
		{
			foreach (FlowerShelf shelf in placer.Shelves)
			{
				if (shelf == null || shelf.Slots == null)
				{
					continue;
				}

				foreach (FlowerSlot slot in shelf.Slots)
				{
					if (slot == null)
					{
						continue;
					}

					FlowerPiece[] flowers = slot.GetComponentsInChildren<FlowerPiece>();
					foreach (FlowerPiece flower in flowers)
					{
						DestroyImmediate(flower.gameObject);
					}

					Transform flowerParent = slot.transform.Find("FlowerParent");
					if (flowerParent != null)
					{
						while (flowerParent.childCount > 0)
						{
							DestroyImmediate(flowerParent.GetChild(0).gameObject);
						}
					}
				}
			}
		}

		private void CreateFlowerInSlot(FlowerSlot slot, FlowerTypeConfig flowerType)
		{
			Transform flowerParent = slot.transform.Find("FlowerParent");
			if (flowerParent == null)
			{
				GameObject parentObj = new("FlowerParent");
				parentObj.transform.SetParent(slot.transform);
				parentObj.transform.localPosition = Vector3.zero;
				parentObj.transform.localScale = Vector3.one;
				flowerParent = parentObj.transform;
			}

			GameObject flowerObj = new($"Flower_{flowerType.FlowerTypeId}");
			flowerObj.transform.SetParent(flowerParent);
			flowerObj.transform.localPosition = Vector3.zero;
			flowerObj.transform.localScale = Vector3.one;

			FlowerPiece flowerPiece = flowerObj.AddComponent<FlowerPiece>();

			SerializedObject flowerSO = new(flowerPiece);
			flowerSO.FindProperty("_flowerType").intValue = flowerType.FlowerTypeId;
			flowerSO.FindProperty("_bouquetSprite").objectReferenceValue = flowerType.BouquetSprite;

			SpriteRenderer spriteRenderer = flowerObj.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite = flowerType.FlowerSprite;
			spriteRenderer.sortingOrder = 10;
			flowerSO.FindProperty("_spriteRenderer").objectReferenceValue = spriteRenderer;

			BoxCollider2D collider = flowerObj.AddComponent<BoxCollider2D>();
			flowerSO.FindProperty("_collider").objectReferenceValue = collider;

			flowerSO.ApplyModifiedProperties();

			EditorUtility.SetDirty(flowerPiece);
			EditorUtility.SetDirty(slot);
		}

		private void CreateFlowerInSlot(FlowerSlot slot, FlowerData flowerData)
		{
			Transform flowerParent = slot.transform.Find("FlowerParent");
			if (flowerParent == null)
			{
				GameObject parentObj = new("FlowerParent");
				parentObj.transform.SetParent(slot.transform);
				parentObj.transform.localPosition = Vector3.zero;
				parentObj.transform.localScale = Vector3.one;
				flowerParent = parentObj.transform;
			}

			GameObject flowerObj = new($"Flower_{flowerData.FlowerType}");
			flowerObj.transform.SetParent(flowerParent);
			flowerObj.transform.localPosition = Vector3.zero;
			flowerObj.transform.localScale = Vector3.one;

			FlowerPiece flowerPiece = flowerObj.AddComponent<FlowerPiece>();

			SerializedObject flowerSO = new(flowerPiece);
			flowerSO.FindProperty("_flowerType").intValue = flowerData.FlowerType;
			flowerSO.FindProperty("_bouquetSprite").objectReferenceValue = flowerData.BouquetSprite;

			SpriteRenderer spriteRenderer = flowerObj.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite = flowerData.FlowerSprite;
			spriteRenderer.sortingOrder = 10;
			flowerSO.FindProperty("_spriteRenderer").objectReferenceValue = spriteRenderer;

			BoxCollider2D collider = flowerObj.AddComponent<BoxCollider2D>();
			flowerSO.FindProperty("_collider").objectReferenceValue = collider;

			flowerSO.ApplyModifiedProperties();

			EditorUtility.SetDirty(flowerPiece);
			EditorUtility.SetDirty(slot);
		}

		private void AdjustFlowerParentPosition(FlowerShelfPiecePlacer placer, float yPosition)
		{
			if (placer.Shelves == null || placer.Shelves.Count == 0)
			{
				Debug.LogWarning("No shelves found!");
				return;
			}

			Undo.RegisterCompleteObjectUndo(placer.transform, "Adjust Flower Parent Position");

			int adjustedCount = 0;

			foreach (FlowerShelf shelf in placer.Shelves)
			{
				if (shelf == null || shelf.Slots == null)
				{
					continue;
				}

				foreach (FlowerSlot slot in shelf.Slots)
				{
					if (slot == null)
					{
						continue;
					}

					// Находим FlowerParent
					Transform flowerParent = slot.transform.Find("FlowerParent");
					if (flowerParent != null)
					{
						Vector3 newPosition = flowerParent.localPosition;
						newPosition.y = yPosition;
						flowerParent.localPosition = newPosition;

						Undo.RecordObject(flowerParent, "Adjust Flower Parent Position");
						EditorUtility.SetDirty(flowerParent);

						adjustedCount++;
					}
				}
			}

			EditorUtility.SetDirty(placer);
			Debug.Log($"Adjusted Y position to {yPosition} for {adjustedCount} FlowerParent objects!");
		}

		private void TransferSlotSpritesToFlowers(FlowerShelfPiecePlacer placer)
		{
			if (placer.Shelves == null || placer.Shelves.Count == 0)
			{
				Debug.LogWarning("No shelves found!");
				return;
			}

			Undo.RegisterCompleteObjectUndo(placer.transform, "Transfer Slot Sprites to Flowers");

			int transferredCount = 0;
			int removedCount = 0;

			foreach (FlowerShelf shelf in placer.Shelves)
			{
				if (shelf == null || shelf.Slots == null)
				{
					continue;
				}

				foreach (FlowerSlot slot in shelf.Slots)
				{
					if (slot == null)
					{
						continue;
					}

					// Ищем цветок в слоте
					FlowerPiece flower = slot.GetComponentInChildren<FlowerPiece>();

					if (flower != null)
					{
						// Если есть цветок - переносим спрайт
						if (TransferSlotSpriteToFlower(slot, flower))
						{
							transferredCount++;
						}
					}
					else
					{
						// Если нет цветка - удаляем спрайт
						if (RemoveSlotSprite(slot))
						{
							removedCount++;
						}
					}
				}
			}

			EditorUtility.SetDirty(placer);
			Debug.Log($"Transfer complete! Transferred: {transferredCount}, Removed: {removedCount}");
		}

		private bool TransferSlotSpriteToFlower(FlowerSlot slot, FlowerPiece flower)
		{
			if (slot == null || flower == null)
			{
				return false;
			}

			// Ищем SpriteRenderer в слоте (не в child объектах)
			SpriteRenderer slotSpriteRenderer = slot.GetComponent<SpriteRenderer>();

			if (slotSpriteRenderer == null)
			{
				return false;
			}

			// Проверяем, не был ли уже перенесен спрайт
			Transform existingSlotSprite = flower.transform.Find("SlotSprite");
			if (existingSlotSprite != null)
			{
				Debug.LogWarning($"SlotSprite already exists in {flower.name}. Removing old one.");
				Undo.DestroyObjectImmediate(existingSlotSprite.gameObject);
			}

			// Создаем новый GameObject для спрайта слота как child цветка
			GameObject slotSpriteObject = new("SlotSprite");
			Undo.RegisterCreatedObjectUndo(slotSpriteObject, "Create SlotSprite");

			slotSpriteObject.transform.SetParent(flower.transform);
			slotSpriteObject.transform.position = slotSpriteRenderer.transform.position;
			slotSpriteObject.transform.localRotation = Quaternion.identity;
			slotSpriteObject.transform.localScale = Vector3.one;

			// Копируем SpriteRenderer на новый объект
			SpriteRenderer newSpriteRenderer = slotSpriteObject.AddComponent<SpriteRenderer>();
			newSpriteRenderer.sprite = slotSpriteRenderer.sprite;
			newSpriteRenderer.color = slotSpriteRenderer.color;
			newSpriteRenderer.sortingLayerID = slotSpriteRenderer.sortingLayerID;
			newSpriteRenderer.sortingOrder = slotSpriteRenderer.sortingOrder;
			newSpriteRenderer.flipX = slotSpriteRenderer.flipX;
			newSpriteRenderer.flipY = slotSpriteRenderer.flipY;

			// Удаляем оригинальный SpriteRenderer из слота
			Undo.DestroyObjectImmediate(slotSpriteRenderer);

			// Расширяем BoxCollider2D цветка
			ExpandFlowerCollider(flower, newSpriteRenderer);

			EditorUtility.SetDirty(flower);
			EditorUtility.SetDirty(slot);

			return true;
		}

		private bool RemoveSlotSprite(FlowerSlot slot)
		{
			if (slot == null)
			{
				return false;
			}

			SpriteRenderer slotSpriteRenderer = slot.GetComponent<SpriteRenderer>();

			if (slotSpriteRenderer != null)
			{
				Undo.DestroyObjectImmediate(slotSpriteRenderer);
				EditorUtility.SetDirty(slot);
				return true;
			}

			return false;
		}

		private void ExpandFlowerCollider(FlowerPiece flower, SpriteRenderer slotSprite)
		{
			if (flower == null || slotSprite == null)
			{
				return;
			}

			BoxCollider2D flowerCollider = flower.GetComponent<BoxCollider2D>();

			if (flowerCollider == null)
			{
				Debug.LogWarning($"No BoxCollider2D found on {flower.name}");
				return;
			}

			// Получаем SpriteRenderer цветка
			SpriteRenderer flowerSpriteRenderer = flower.SpriteRenderer;
			if (flowerSpriteRenderer == null || flowerSpriteRenderer.sprite == null)
			{
				Debug.LogWarning($"No SpriteRenderer or sprite found on {flower.name}");
				return;
			}

			if (slotSprite.sprite == null)
			{
				Debug.LogWarning("Slot sprite is null");
				return;
			}

			// Получаем bounds цветка и спрайта слота
			Bounds flowerBounds = flowerSpriteRenderer.bounds;
			Bounds slotSpriteBounds = slotSprite.bounds;

			// Объединяем bounds
			Bounds combinedBounds = flowerBounds;
			combinedBounds.Encapsulate(slotSpriteBounds);

			// Конвертируем в локальные координаты цветка
			Vector2 localCenter = flower.transform.InverseTransformPoint(combinedBounds.center);
			Vector2 localSize = new(
			                        combinedBounds.size.x / flower.transform.lossyScale.x,
			                        combinedBounds.size.y / flower.transform.lossyScale.y
			                       );

			// Обновляем коллайдер
			Undo.RecordObject(flowerCollider, "Expand Flower Collider");
			flowerCollider.offset = localCenter;
			flowerCollider.size = localSize;

			EditorUtility.SetDirty(flowerCollider);
		}

		private class FlowerData
		{
			public Sprite BouquetSprite;
			public Sprite FlowerSprite;
			public int FlowerType;
		}
	}
}