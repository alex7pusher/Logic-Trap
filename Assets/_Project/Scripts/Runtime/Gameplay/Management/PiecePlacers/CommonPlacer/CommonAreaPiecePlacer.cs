using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.CommonPlacer
{
    public class CommonAreaPiecePlacer : LevelPiecePlacer
    {
        [SerializeField] private CommonPieceArea[] _areas;

        public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
        {
            foreach (CommonPieceArea area in _areas)
            {
                if (area.IsPieceInArea(placementInfo.Piece))
                    return true;
            }

            return false;
        }
    }
}