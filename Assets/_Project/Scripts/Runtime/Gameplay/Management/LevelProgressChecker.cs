using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using SeekAndSort.Runtime.Gameplay.Management.PiecePlacers;

namespace SeekAndSort.Runtime.Gameplay.Management
{
    [UsedImplicitly]
    public class LevelProgressChecker
    {
        private LevelPiecePlacer _piecePlacer;

        public event Action OnAllPiecesCorrect; 
        
        public void StartWork(LevelPiecePlacer piecePlacer)
        {
            _piecePlacer = piecePlacer;

            _piecePlacer.OnAllPiecesCorrect += () => OnAllPiecesCorrect?.Invoke();
        }

        public void Dispose()
        {
            
        }
    }
}