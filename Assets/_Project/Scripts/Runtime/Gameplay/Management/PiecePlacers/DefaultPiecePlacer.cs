namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers
{
    public class DefaultPiecePlacer : LevelPiecePlacer
    {
        public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
        {
            bool isPositionCorrect = placementInfo.GetDistanceToCorrectPosition() <= _snapping;
            bool isRotationCorrect = placementInfo.GetDistanceToCorrectRotation() <= 1;

            return isPositionCorrect && isRotationCorrect;
        }
    }
}