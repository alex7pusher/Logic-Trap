using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.StagedPlacer
{
    [Serializable]
    public class PiecesStage
    {
        [field: SerializeField] public string StageName { get; private set; }
        [SerializeField] private LevelPiece[] _pieces;
        
        private readonly List<LevelPiece> _currentPieces = new();
        
        public IReadOnlyList<LevelPiece> Pieces => _pieces;
        public bool IsCompleted => _pieces.All(x => _currentPieces.Contains(x));
        
        public void RegisterPiece(LevelPiece piece)
        {
            if (!_pieces.Contains(piece))
            {
                Debug.LogError("Can not register wrong piece");
                return;
            }
            
            if (_currentPieces.Contains(piece))
                return;
            
            _currentPieces.Add(piece);
        }
        
        public void UnregisterPiece(LevelPiece piece)
        {
            if (_currentPieces.Contains(piece))
                _currentPieces.Remove(piece);
        }

        public void Hide()
        {
            foreach (LevelPiece piece in _pieces)
            {
                piece.Hide().Forget();
            }
        }
    }
}