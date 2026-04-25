using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.FlowerShelfPlacer
{
	public class FlowerShelfPiecePlacer : LevelPiecePlacer, IGameplayCameraReceiver, IBannerOffsetReceiver
	{
		[SerializeField] private List<FlowerShelf> _shelves;
		[SerializeField] private FlowerShelfLayoutManager _layoutManager;
		[SerializeField] private float _shelfFallDuration = 0.5f;

		[SerializeField] private FlowerTypesConfig _flowerTypes;

		private readonly List<FlowerPiece> _flowerPieces = new();
		private Camera _gameplayCamera;
		private float _shelfSpacing = 200f;

		public List<FlowerShelf> Shelves => _shelves;
		public FlowerTypesConfig FlowerTypes => _flowerTypes;

		public override bool OverrideCompletion => true;

		public override void SetupInitial()
		{
			foreach (FlowerShelf shelf in _shelves)
			{
				shelf.Initialize();
			}
		}

		void IBannerOffsetReceiver.ReceiveBannerOffset(float yBannerOffset)
		{
			Debug.Log("Received banner offset: " + yBannerOffset);
			_layoutManager.AddAdditionalBottomMargin(yBannerOffset);
		}

		void IGameplayCameraReceiver.ReceiveGameplayCamera(Camera gameplayCamera)
		{
			_gameplayCamera = gameplayCamera;

			if (_layoutManager != null)
			{
				Debug.Log("Setting up LayoutManager with gameplay camera");
				_layoutManager.SetupCamera(_gameplayCamera);

				
			}

			foreach (FlowerShelf shelf in _shelves)
			{
				foreach (FlowerSlot slot in shelf.Slots)
				{
					if (slot.CurrentFlower != null)
					{
						slot.CurrentFlower.SetCamera(_gameplayCamera);
					}
				}
			}
		}

		public override event Action OnAllPiecesCorrect;

		protected override UniTask InitializeInternal()
		{
			transform.localPosition = Vector3.zero;

			if (_layoutManager == null)
			{
				_layoutManager = GetComponent<FlowerShelfLayoutManager>();
			}
			
			_layoutManager.Initialize();
			_shelfSpacing = _layoutManager.ShelfSpacing;

			if (_layoutManager != null)
			{
				_shelves = _layoutManager.GetShelves();
				Debug.Log($"Got {_shelves.Count} shelves from LayoutManager");
			}

			foreach (FlowerShelf shelf in _shelves)
			{
				shelf.OnShelfCompleted += HandleShelfCompleted;
			}

			foreach (FlowerShelf shelf in _shelves)
			{
				foreach (FlowerSlot slot in shelf.Slots)
				{
					if (slot.CurrentFlower != null)
					{
						_flowerPieces.Add(slot.CurrentFlower);
						slot.CurrentFlower.Initialize();
						//slot.CurrentFlower.OnFlowerDragStart += HandleFlowerDragStart;
						slot.CurrentFlower.OnFlowerDragEnd += HandleFlowerDragEnd;
					}
				}
			}

			return base.InitializeInternal();
		}

		public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
		{
			return false;
		}

		private async void HandleFlowerDragEnd(FlowerPiece flower, Vector3 worldPosition)
		{
			foreach (FlowerShelf shelf in _shelves)
			{
				// shelf.UnhighlightAllSlots();
			}

			FlowerSlot closestSlot = FindClosestEmptySlot(worldPosition);

			if (closestSlot != null && Vector3.Distance(worldPosition, closestSlot.transform.position) < 150f)
			{
				FlowerSlot previousSlot = flower.CurrentSlot;
				if (previousSlot != null)
				{
					previousSlot.RemoveFlower();
				}

				await closestSlot.PlaceFlower(flower);

				FlowerShelf shelf = closestSlot.GetComponentInParent<FlowerShelf>();
				if (shelf != null)
				{
					shelf.CheckCompletion();
				}

				if (previousSlot != null)
				{
					FlowerShelf previousShelf = previousSlot.GetComponentInParent<FlowerShelf>();
					if (previousShelf != null)
					{
						previousShelf.CheckCompletion();
					}
				}
			}
			else
			{
				await flower.ReturnToSlot();
			}

			CheckLevelCompletion();
		}

		private FlowerSlot FindClosestEmptySlot(Vector3 position)
		{
			FlowerSlot closestSlot = null;
			float minDistance = float.MaxValue;

			foreach (FlowerShelf shelf in _shelves)
			{
				if (!shelf.gameObject.activeInHierarchy)
				{
					continue;
				}

				foreach (FlowerSlot slot in shelf.Slots)
				{
					if (!slot.IsEmpty) continue;

					float distance = Vector3.Distance(position, slot.transform.position);
					if (distance < minDistance)
					{
						minDistance = distance;
						closestSlot = slot;
					}
				}
			}

			return closestSlot;
		}

		private async void HandleShelfCompleted(FlowerShelf completedShelf)
		{
			await completedShelf.ShowBouquet();

			_shelves.Remove(completedShelf);
			await completedShelf.Disappear();

			await ApplyGravityToShelves();

			CheckLevelCompletion();
		}

		private async UniTask ApplyGravityToShelves()
		{
			List<FlowerShelf> activeShelves = _shelves
			                                 .Where(s => s.gameObject.activeInHierarchy)
			                                 .OrderBy(s => s.transform.localPosition.y)
			                                 .ToList();

			List<UniTask> moveTasks = new();

			float bottomY = _layoutManager != null ? _layoutManager.GetBottomShelfY() : 0f;

			for (int i = 0; i < activeShelves.Count; i++)
			{
				FlowerShelf shelf = activeShelves[i];
				Debug.Log("_shelfSpacing = " + _shelfSpacing);
				float yPosition = bottomY + i * _shelfSpacing;
				Vector3 newPosition = new(shelf.transform.localPosition.x, yPosition, shelf.transform.localPosition.z);
				moveTasks.Add(shelf.MoveToPosition(newPosition, _shelfFallDuration));

				Debug.Log($"Shelf {i} moving to Y: {yPosition}");
			}

			await UniTask.WhenAll(moveTasks);
		}

		private void CheckLevelCompletion()
		{
			List<FlowerShelf> activeShelves = _shelves.Where(s => s.gameObject.activeInHierarchy).ToList();

			if (activeShelves.Count == 1)
			{
				FlowerShelf lastShelf = activeShelves[0];
				int filledSlots = lastShelf.Slots.Count(s => !s.IsEmpty);

				if (filledSlots == lastShelf.Slots.Count - 1)
				{
					// Проверяем, что все 5 цветов одного типа
					List<FlowerPiece> flowers = lastShelf.Slots
					                                     .Where(s => !s.IsEmpty)
					                                     .Select(s => s.CurrentFlower)
					                                     .ToList();

					if (flowers.Count == lastShelf.Slots.Count - 1)
					{
						int firstType = flowers[0].FlowerType;
						bool allSameType = flowers.All(f => f.FlowerType == firstType);

						if (allSameType)
						{
							FinishLevel();
						}
					}
				}
			}
		}

		private async void FinishLevel()
		{
			await FinishProcessors();
			OnAllPiecesCorrect?.Invoke();
		}

		public override void Dispose()
		{
			base.Dispose();

			foreach (FlowerShelf shelf in _shelves)
			{
				shelf.OnShelfCompleted -= HandleShelfCompleted;
			}

			foreach (FlowerPiece flower in _flowerPieces)
			{
				//flower.OnFlowerDragStart -= HandleFlowerDragStart;
				flower.OnFlowerDragEnd -= HandleFlowerDragEnd;
			}

			_flowerPieces.Clear();
		}
	}
}