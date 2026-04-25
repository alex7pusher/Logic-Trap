using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.ClickPlacer
{
	public class ClickPiecePlacer : LevelPiecePlacer
	{
		private readonly HashSet<LevelPiece> _clickedLevelPieces = new();

		public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
		{
			return _clickedLevelPieces.Contains(placementInfo.Piece);
		}

		public override UniTask HandlePiecePlacedInternal(PiecePlacementInfo placementInfo)
		{
			_clickedLevelPieces.Add(placementInfo.Piece);
			
			return UniTask.CompletedTask;
		}
	}
}