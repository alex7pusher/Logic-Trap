using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.GroupedPlacer
{
    public class PlacePoint : MonoBehaviour
    {
        public LevelPiece Piece;

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(transform.position, 10);
        }
    }
}