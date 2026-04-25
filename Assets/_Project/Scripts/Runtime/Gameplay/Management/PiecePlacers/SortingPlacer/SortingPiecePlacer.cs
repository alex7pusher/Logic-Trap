using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.SortingPlacer
{
    public class SortingPiecePlacer : LevelPiecePlacer
    {
        [SerializeField] private MutuallyCorrectPiecesGroup[] _pieceGroups;
        [SerializeField] private SnapType _snapType = SnapType.AllAxes;

        public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
        {
            MutuallyCorrectPiecesGroup group = _pieceGroups
               .FirstOrDefault(x => x.Pieces.Contains(placementInfo.Piece));

            if (group == null)
            {
                bool isPositionCorrect = Vector3.Distance(placementInfo.CorrectPosition, placementInfo.Position) <= _snapping;
                bool isRotationCorrect = Vector3.Distance(placementInfo.CorrectLocalRotation, placementInfo.LocalRotation) <= 1;

                return isPositionCorrect && isRotationCorrect;
            }

            foreach (LevelPiece piece in group.Pieces)
            {
                Vector3 correctPosition = piece.GetPlacementInfo().CorrectPosition;
                Vector3 correctRotation = piece.GetPlacementInfo().CorrectLocalRotation;
                PiecePlacementInfo correctLocation = PiecePlacementInfo.FromInfoWithNewCorrectLocation(placementInfo, correctPosition, correctRotation);
                
                bool isPositionCorrect = Vector3.Distance(correctLocation.CorrectPosition, correctLocation.Position) <= _snapping;
                bool isRotationCorrect = Vector3.Distance(correctLocation.CorrectLocalRotation, correctLocation.LocalRotation) <= 1;

                if (isPositionCorrect && isRotationCorrect)
                {
                    return true;
                }
                    
            }

            return false;
        }

        private PiecePlacementInfo TryFindPlacementInGroups(PiecePlacementInfo placementInfo)
        {
            MutuallyCorrectPiecesGroup group = _pieceGroups
               .FirstOrDefault(x => x.Pieces.Contains(placementInfo.Piece));
            
            if (group == null)
                return placementInfo;
            
            foreach (LevelPiece piece in group.Pieces)
            {
                Vector3 correctPosition = piece.GetPlacementInfo().CorrectPosition;
                Vector3 correctRotation = piece.GetPlacementInfo().CorrectLocalRotation;
                PiecePlacementInfo correctLocation = PiecePlacementInfo.FromInfoWithNewCorrectLocation(placementInfo, correctPosition, correctRotation);
                
                bool isPositionCorrect = correctLocation.GetDistanceToCorrectPosition() <= _snapping;
                bool isRotationCorrect = correctLocation.GetDistanceToCorrectRotation() <= 1;

                if (isPositionCorrect && isRotationCorrect)
                {
                    return correctLocation;
                }
            }
            
            return placementInfo;
        }

        public override async UniTask HandlePiecePlacedInternal(PiecePlacementInfo placementInfo)
        {
            bool isCorrect = CheckIfCorrect(placementInfo);

            LevelPiece piece = placementInfo.Piece;
            
            if (isCorrect)
            {
                await piece.SnapToPosition(GetCorrectPosition(placementInfo));
                piece.HandlePlacedCorrect().Forget();
            }
            else
            {
                foreach (LevelPiece pieceInLevel in _pieces)
                {
                    Vector3 correctPosition = pieceInLevel.GetPlacementInfo().CorrectPosition;
                    Vector3 correctRotation = pieceInLevel.GetPlacementInfo().CorrectLocalRotation;
                    PiecePlacementInfo correctLocation = PiecePlacementInfo.FromInfoWithNewCorrectLocation(placementInfo, correctPosition, correctRotation);
                    
                    if (CheckIfCorrect(correctLocation))
                    {
                        await piece.SnapToPosition(correctLocation.CorrectPosition);
                        return;
                    }
                }
                piece.HandlePlacedIncorrect();
            }
        }

        private Vector3 GetCorrectPosition(PiecePlacementInfo placementInfo)
        {
            Vector3 correctPosition = TryFindPlacementInGroups(placementInfo).CorrectPosition;

            if (_snapType == SnapType.OnlyX)
            {
                correctPosition = new Vector3(correctPosition.x, placementInfo.Position.y, placementInfo.Position.z);
            }
            
            if (_snapType == SnapType.OnlyY)
            {
                correctPosition = new Vector3(placementInfo.Position.x, correctPosition.y, placementInfo.Position.z);
            }

            return correctPosition;
        }

        public void RegisterGroups(List<List<LevelPiece>> pieceGroups)
        {
            if (pieceGroups == null || pieceGroups.Count == 0)
                return;
            
            _pieceGroups = new MutuallyCorrectPiecesGroup[pieceGroups.Count()];

            for (int index = 0; index < _pieceGroups.Length; index++)
            {
                _pieceGroups[index] = new MutuallyCorrectPiecesGroup();
                MutuallyCorrectPiecesGroup group = _pieceGroups[index];
                group.RegisterPieces(pieceGroups[index]);
            }
        }
    }
}