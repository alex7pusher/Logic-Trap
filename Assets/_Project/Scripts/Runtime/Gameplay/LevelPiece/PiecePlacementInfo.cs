using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay
{
    public record PiecePlacementInfo(
        LevelPiece Piece,
        Vector3    StartPosition,
        Vector3    Position,
        Vector3    CorrectPosition,
        Vector3    LocalRotation,
        Vector3    CorrectLocalRotation)
    {
        public static PiecePlacementInfo FromInfoWithNewCorrectLocation(
            PiecePlacementInfo info,
            Vector3 correctPosition,
            Vector3 correctRotation)
        {
            return info with { CorrectPosition = correctPosition, CorrectLocalRotation = correctRotation };
        }
        
        public float GetDistanceToCorrectPosition()
        {
            return Vector3.Distance(Position, CorrectPosition);
        }
        
        public float GetDistanceToCorrectRotation()
        {
            return Vector3.Distance(LocalRotation, CorrectLocalRotation);
        }
    }
}