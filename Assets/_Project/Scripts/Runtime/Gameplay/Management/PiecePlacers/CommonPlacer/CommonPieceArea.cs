using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.CommonPlacer
{
    public class CommonPieceArea : MonoBehaviour
    {
        [SerializeField] private Collider2D _areaCollider;
        [SerializeField] private LevelPiece[] _includedPieces;

        private readonly HashSet<LevelPiece> _correctPieces = new();
        
        public bool IsPieceInArea(LevelPiece piece)
        {
            if (!_includedPieces.Contains(piece))
                return false;
            
            Collider2D pieceCollider = piece.Collider2D;
            
            if (pieceCollider == null && _correctPieces.Contains(piece))
            {
                return true;
            }

            if (_areaCollider == null || pieceCollider == null)
            {
                Debug.LogWarning("Colliders are missing on either the area or the piece.");
                return false;
            }
            
            bool correct = _areaCollider.bounds.Intersects(pieceCollider.bounds);
            if (correct)
            {
                _correctPieces.Add(piece);
            }
            else
            {
                _correctPieces.Remove(piece);
            }

            return correct;
        }
    }
}