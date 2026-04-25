using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.FlowerShelfPlacer
{
	public class FlowerSlot : MonoBehaviour
	{
		[SerializeField] private Transform _flowerParent;

		private FlowerPiece _currentFlower;

		public FlowerPiece CurrentFlower => _currentFlower;
		public bool IsEmpty => _currentFlower == null;

		public void Initialize()
		{
			// Если в слоте уже есть цветок при инициализации
			if (_flowerParent != null && _flowerParent.childCount > 0)
			{
				_currentFlower = _flowerParent.GetComponentInChildren<FlowerPiece>();
				if (_currentFlower != null)
				{
					_currentFlower.SetSlot(this);
				}
			}
		}

		public async UniTask PlaceFlower(FlowerPiece flower)
		{
			_currentFlower = flower;
			flower.SetSlot(this);

			if (_flowerParent != null)
			{
				flower.transform.SetParent(_flowerParent);
			}
			else
			{
				flower.transform.SetParent(transform);
			}

			// Анимация перемещения к слоту
			await flower.transform.DOLocalMove(Vector3.zero, 0.2f).SetEase(Ease.OutQuad).AsyncWaitForCompletion();
		}

		public void RemoveFlower()
		{
			if (_currentFlower != null)
			{
				_currentFlower.SetSlot(null);
				_currentFlower = null;
			}
		}
	}
}
