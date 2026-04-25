using System;
using System.Collections.Generic;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.SortingPlacer
{
    [Serializable]
    public class MutuallyCorrectPiecesGroup
    {
        [field:SerializeField] public List<LevelPiece> Pieces { get; private set; }

        public void RegisterPieces(List<LevelPiece> pieceGroup)
        {
            Pieces = pieceGroup;
        }
    }
}