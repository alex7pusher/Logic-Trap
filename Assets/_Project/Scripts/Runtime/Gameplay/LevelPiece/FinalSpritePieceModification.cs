using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay
{
	public class FinalSpritePieceModification : LevelPieceModification
	{
		[SerializeField] private GameObject _startSprite;
		[SerializeField] private GameObject _finalSprite;

		public override void OnAwake()
		{
			_finalSprite.SetActive(false);
		}

		public void SetTransform(Vector3 origin)
		{
			transform.position = origin;
		}

		public GameObject SetupSprite(Sprite finishSprite, int sortingOrder)
		{
			_finalSprite = new GameObject("Finish Sprite");
			_finalSprite.transform.SetParent(transform);
			_finalSprite.transform.localPosition = Vector3.zero;
			
			SpriteRenderer spriteRenderer = _finalSprite.AddComponent<SpriteRenderer>();
			spriteRenderer.sortingOrder = sortingOrder;
			spriteRenderer.sprite       = finishSprite;

			return _finalSprite;
		}

		public void SetStartSprite(GameObject startSprite)
		{
			_startSprite = startSprite;
		}

		// public void SetFinalSprite(GameObject finalSprite)
		// {
		// 	_finalSprite = finalSprite;
		// }

		public override void HandleCaught()
		{
			_startSprite.SetActive(false);
			_finalSprite.SetActive(true);
		}

		public override void HandlePlacedIncorrect()
		{
			_startSprite.SetActive(true);
			_finalSprite.SetActive(false);
		}

		public override UniTask HandleClicked()
		{
			return UniTask.CompletedTask;
		}
	}
}