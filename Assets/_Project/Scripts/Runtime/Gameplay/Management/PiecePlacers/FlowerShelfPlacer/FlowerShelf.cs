using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.FlowerShelfPlacer
{
	public class FlowerShelf : MonoBehaviour
	{
		[SerializeField] private List<FlowerSlot> _slots;

		public List<FlowerSlot> Slots => _slots;

#if UNITY_EDITOR
		[ContextMenu("Collect Slots")]
		public void CollectSlots()
		{
			_slots = new List<FlowerSlot>(GetComponentsInChildren<FlowerSlot>());
		}
#endif
		public event Action<FlowerShelf> OnShelfCompleted;

		public void Initialize()
		{
			foreach (FlowerSlot slot in _slots)
			{
				slot.Initialize();
			}
		}

		public void CheckCompletion()
		{
			if (_slots.All(s => !s.IsEmpty))
			{
				int firstType = _slots[0].CurrentFlower.FlowerType;
				bool allSameType = _slots.All(s => s.CurrentFlower.FlowerType == firstType);

				if (allSameType)
				{
					OnShelfCompleted?.Invoke(this);
				}
			}
		}

		public async UniTask ShowBouquet()
		{
			Sprite bouquetSprite = null;
			FlowerPiece firstFlower = _slots.FirstOrDefault(s => !s.IsEmpty)?.CurrentFlower;
			if (firstFlower != null)
			{
				bouquetSprite = firstFlower.BouquetSprite;
			}

			if (bouquetSprite == null)
			{
				Debug.LogWarning("ShowBouquet: bouquetSprite is null!");
				await UniTask.WaitForSeconds(0.5f);
				return;
			}

			Debug.Log("ShowBouquet: Replacing flower sprites with bouquet sprite");
			
			List<FlowerPiece> flowers = new();
			foreach (FlowerSlot slot in _slots)
			{
				if (!slot.IsEmpty && slot.CurrentFlower != null)
				{
					FlowerPiece flower = slot.CurrentFlower;
					flowers.Add(flower);
					
					if (flower.SpriteRenderer != null)
					{
						flower.SpriteRenderer.sprite = bouquetSprite;
					}
				}
			}

			await ShowScaleAnimation(flowers);
			
			// Sequence pulseSequence = DOTween.Sequence();
			// foreach (FlowerPiece flower in flowers)
			// {
			// 	pulseSequence.Join(flower.transform.DOScale(flower.transform.localScale * 1.1f, 0.3f));
			// }
			//
			// pulseSequence.Append(flowers[0].transform.DOScale(flowers[0].transform.localScale, 0.3f));
			// foreach (FlowerPiece flower in flowers.Skip(1))
			// {
			// 	pulseSequence.Join(flower.transform.DOScale(flower.transform.localScale, 0.3f));
			// }
			//
			// pulseSequence.SetLoops(2);
			// await pulseSequence.AsyncWaitForCompletion();
			
			await UniTask.WaitForSeconds(0.25f);
		}

		private static async Task ShowScaleAnimation(List<FlowerPiece> flowers)
		{
			List<UniTask> shrinkTasks = new();
			foreach (FlowerPiece flower in flowers)
			{
				shrinkTasks.Add(flower.transform
				                      .DOScale(flower.transform.localScale * 0.8f, 0.3f)
				                      .SetEase(Ease.InBack)
				                      .AsyncWaitForCompletion().AsUniTask());
			}

			await UniTask.WhenAll(shrinkTasks);

			List<UniTask> growTasks = new();
			foreach (FlowerPiece flower in flowers)
			{
				growTasks.Add(flower.transform
				                    .DOScale(flower.transform.localScale * 1.25f, 0.5f)
				                    .SetEase(Ease.OutBack)
				                    .AsyncWaitForCompletion().AsUniTask());
			}

			await UniTask.WhenAll(growTasks);
		}

		public async UniTask Disappear()
		{
			await transform.DOScale(Vector3.zero, 0.25f).SetEase(Ease.InBack).AsyncWaitForCompletion();
			gameObject.SetActive(false);
		}

		public async UniTask MoveToPosition(Vector3 targetPosition, float duration)
		{
			await transform.DOLocalMove(targetPosition, duration).SetEase(Ease.OutBounce).AsyncWaitForCompletion();
		}
	}
}