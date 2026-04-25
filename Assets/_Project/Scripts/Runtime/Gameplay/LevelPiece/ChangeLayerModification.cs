using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay
{
	public class ChangeLayerModification : LevelPieceModification
	{
		[SerializeField] private SpriteRenderer _renderer;
		[SerializeField] private int _newOrder;
		
		public override void HandleCaught()
		{
			_renderer.sortingOrder = _newOrder;
		}

		public override void HandlePlacedIncorrect()
		{
			
		}

		public override UniTask HandleClicked()
		{
			return UniTask.CompletedTask;
		}
	}
}