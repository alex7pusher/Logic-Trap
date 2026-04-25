using Cysharp.Threading.Tasks;
using SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.Common;
using UnityEngine;
using UnityEngine.Serialization;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.SwipeAndPlacePlacer
{
	public class SwipeAndPlacePiecePlacer : LevelPiecePlacer
	{
		[SerializeField] private SwipeArea _swipeArea;
		[SerializeField] private SwipingObject _swipingObject;
		[SerializeField] private float _thresholdToSwipe = 50f;

		private Vector3 CorrectPiecePos => transform.InverseTransformPoint(_swipingObject.TargetTransform.position);

		protected override UniTask InitializeInternal()
		{
			_swipeArea.OnSwiped += HandleSwiped;
			return base.InitializeInternal();
		}

		public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
		{
			return Vector3.Distance(placementInfo.Position, CorrectPiecePos) <= _snapping;
		}

		public override async UniTask HandlePiecePlacedInternal(PiecePlacementInfo placementInfo)
		{
			bool isCorrect = CheckIfCorrect(placementInfo);

			LevelPiece piece = placementInfo.Piece;
            
			if (isCorrect)
			{
				await piece.SnapToPosition(CorrectPiecePos);
				piece.HandlePlacedCorrect().Forget();
			}
			else
			{
				piece.HandlePlacedIncorrect();
			}
		}

		private void HandleSwiped(Vector2 delta)
		{
			if (Mathf.Abs(delta.y) < _thresholdToSwipe)
			{
				return;
			}

			foreach (LevelPiece piece in _pieces)
			{
				piece.SpriteRenderer.sortingOrder = 10;
			}
			
			_swipingObject.Swipe(delta.y > 0);
		}
	}
}