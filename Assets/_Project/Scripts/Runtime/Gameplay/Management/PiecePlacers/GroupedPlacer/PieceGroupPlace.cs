using System.Linq;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.GroupedPlacer
{
    public class PieceGroupPlace : MonoBehaviour
    {
        [SerializeField] private SnapType _snapAxis;
        [SerializeField] private float _axisLength;
        [SerializeField] private PiecesGroup _group;
        [SerializeField] private PlacePoint[] _snapPoints;

        private int _index;

        public bool IsPositionCorrect(PiecePlacementInfo pieceInfo, float snapping)
        {
            PlacePoint placePoint = _snapPoints.FirstOrDefault(x => x.Piece == pieceInfo.Piece);
            return _group.Pieces.Contains(pieceInfo.Piece) && placePoint != null;
        }

        public void AddPiece(LevelPiece piece)
        {
            foreach (PlacePoint point in _snapPoints)
            {
                if (point.Piece == null)
                {
                    point.Piece = piece;
                    break;
                }
            }
        }
        
        public bool IsPositionFound(Vector3 position, float snapping)
        {
            if (_snapPoints.FirstOrDefault(x => x.Piece == null) == null)
                return false;
            
            bool isXCorrect;
            bool isYCorrect;

            Vector3 transformPosition = transform.localPosition;
            switch (_snapAxis)
            {
                case SnapType.OnlyX:
                    isXCorrect = Mathf.Abs(position.x - transformPosition.x) <= snapping;
                    isYCorrect = Mathf.Abs(position.y - transformPosition.y) <= _axisLength / 2;
                    return isXCorrect && isYCorrect;
                case SnapType.OnlyY:
                    Debug.Log((position.x - transformPosition.x));
                    Debug.Log(_axisLength / 2);
                    isXCorrect = Mathf.Abs(position.x - transformPosition.x) <= _axisLength / 2;
                    isYCorrect = Mathf.Abs(position.y - transformPosition.y) <= snapping;
                    return isXCorrect && isYCorrect;
                case SnapType.AllAxes:
                    isXCorrect = Mathf.Abs(position.x - transformPosition.x) <= _axisLength / 2;
                    isYCorrect = Mathf.Abs(position.y - transformPosition.y) <= _axisLength / 2;
                    return isXCorrect && isYCorrect;
                default:
                    return false;  
            }
        }

        public Vector3 GetPositionToSnap()
        {
            PlacePoint placePoint = _snapPoints.FirstOrDefault(x => x.Piece == null);
            
            if (placePoint == null)
            {
                Debug.LogError("No available snap points.");
                return transform.localPosition;
            }
            
            Vector3 pointPos = placePoint.transform.localPosition;
            
            if (_snapAxis == SnapType.OnlyX)
            {
                return new Vector3(transform.localPosition.x, pointPos.y, 0);
            }
            if (_snapAxis == SnapType.OnlyY)
            {
                return new Vector3(pointPos.x, transform.localPosition.y, 0);
            }
            return transform.localPosition;
        }

        public void DisposePiece(LevelPiece placementInfoPiece)
        {
            PlacePoint placePoint = _snapPoints.FirstOrDefault(x => x.Piece == placementInfoPiece);
            if (placePoint != null)
            {
                placePoint.Piece = null;
            }
        }
    }
}