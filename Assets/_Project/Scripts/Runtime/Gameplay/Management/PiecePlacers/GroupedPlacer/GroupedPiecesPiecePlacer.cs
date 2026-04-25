using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.GroupedPlacer
{
    public class GroupedPiecesPiecePlacer : LevelPiecePlacer
    {
        [SerializeField] private PieceGroupPlace[] _pieceGroupPlaces;

        public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
        {
            foreach (PieceGroupPlace place in _pieceGroupPlaces)
            {
                if (place.IsPositionCorrect(placementInfo, _snapping))
                    return true;
            }
            
            return false;
        }

        public override async UniTask HandlePiecePlacedInternal(PiecePlacementInfo placementInfo)
        {
            foreach (PieceGroupPlace place in _pieceGroupPlaces)
            {
                place.DisposePiece(placementInfo.Piece);
                
            }
            
            LevelPiece piece = placementInfo.Piece;
            Vector3 snapPosition = piece.transform.localPosition;

            PieceGroupPlace correctPlace = null;
            bool isPlaceFound = false;

            foreach (PieceGroupPlace place in _pieceGroupPlaces)
            {
                if (place.IsPositionFound(placementInfo.Position, _snapping))
                {
                    correctPlace = place;
                    isPlaceFound = true;
                    snapPosition = place.GetPositionToSnap();
                    place.AddPiece(placementInfo.Piece);
                    break;
                }
            }

            if (isPlaceFound)
            {
                await piece.SnapToPosition(snapPosition);
                if (correctPlace.IsPositionCorrect(placementInfo, _snapping))
                {
                    placementInfo.Piece.HandlePlacedCorrect().Forget();
                }
            }
            else
            {
                piece.HandlePlacedIncorrect();
            }
        }
    }
}