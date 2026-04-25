using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.PutAwayPlacer
{
	public class PutAwayPiecePlacer : LevelPiecePlacer
	{
		[SerializeField] private float _minDistanceToPlace = 100;

		public override bool OverrideCompletion => true;
		public override event Action OnAllPiecesCorrect;

		public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
		{
			return Vector3.Distance(placementInfo.Position, placementInfo.StartPosition) >= _minDistanceToPlace;
		}

		public override UniTask HandlePiecePlacedInternal(PiecePlacementInfo placementInfo)
		{
			bool isCorrect = CheckIfCorrect(placementInfo);

			LevelPiece piece = placementInfo.Piece;
            
			if (isCorrect)
			{
				piece.HandlePlacedCorrect().Forget();
			}
			else
			{
				piece.HandlePlacedIncorrect();
			}
			
			if (CheckIfAllPiecesCorrect())
			{
				FinishProcessors().Forget();
				OnAllPiecesCorrect?.Invoke();
			}
			
			return UniTask.CompletedTask;
		}
	}
}