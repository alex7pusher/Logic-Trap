using System;
using System.Collections.Generic;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.GroupedPlacer
{
    [Serializable]
    public class PiecesGroup
    {
        [field:SerializeField] public List<LevelPiece> Pieces { get; private set; }

        public void RegisterPieces(List<LevelPiece> pieceGroup)
        {
            Pieces = pieceGroup;
        }
        
        public bool ContainsBoth(LevelPiece pieceA, LevelPiece pieceB)
        {
            return Pieces.Contains(pieceA) && Pieces.Contains(pieceB);
        }
    }
}