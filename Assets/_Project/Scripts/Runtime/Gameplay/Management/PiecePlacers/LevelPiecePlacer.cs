using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using SeekAndSort.Runtime.Gameplay.Management.LevelFinishProcessors;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers
{
    public abstract class LevelPiecePlacer : MonoBehaviour
    {
        [SerializeField] protected LevelFinishProcessor[] _finishProcessors;
        [SerializeField] private bool _useCustomSnapping;
        [SerializeField] private float _customSnapping;

        protected float _snapping;
        
        protected IEnumerable<LevelPiece> _pieces;

        public virtual bool OverrideCompletion => false;

        public virtual event Action OnAllPiecesCorrect;

        public abstract bool CheckIfCorrect(PiecePlacementInfo placementInfo);

        public virtual void SetupInitial()
        {
            
        }

        public void Initialize()
        {
            InitializeInternal().Forget();
        }

        protected virtual UniTask InitializeInternal()
        {
            return UniTask.CompletedTask;
        }

        public virtual void SetSnapping(float snapping)
        {
            _snapping = snapping;
            
            if (_useCustomSnapping)
                _snapping = _customSnapping;
        }

        public virtual void RegisterPieces(IEnumerable<LevelPiece> pieces)
        {
            _pieces = pieces;

            foreach (LevelPiece piece in _pieces)
            {
                piece.OnPiecePlaced += HandlePiecePlaced;
            }
        }

        protected bool CheckIfAllPiecesCorrect()
        {
            bool isCorrect = true;
            
            foreach (LevelPiece piece in _pieces)
            {
                if (!CheckIfCorrect(piece.GetPlacementInfo()))
                {
                    isCorrect = false;
                    break;
                }
            }

            return isCorrect;
        }

        protected async UniTask FinishProcessors()
        {
            foreach (LevelFinishProcessor processor in _finishProcessors)
            {
                await processor.ProcessLevelFinish();
            }
        }

        protected void TryInvokeAllPiecesCorrect()
        {
            if (CheckIfAllPiecesCorrect())
            {
                OnAllPiecesCorrect?.Invoke();
            }
        }

        private void HandlePiecePlaced(PiecePlacementInfo placementInfo)
        {
            HandlePiecePlacedInternal(placementInfo).Forget();

            if (OverrideCompletion)
                return;

            TryInvokeAllPiecesCorrect();
        }

        public virtual async UniTask HandlePiecePlacedInternal(PiecePlacementInfo placementInfo)
        {
            bool isCorrect = CheckIfCorrect(placementInfo);

            LevelPiece piece = placementInfo.Piece;
            
            if (isCorrect)
            {
                await piece.SnapToPosition(placementInfo.CorrectPosition);
                piece.HandlePlacedCorrect().Forget();
            }
            else
            {
                piece.HandlePlacedIncorrect();
            }
        }

        public virtual void Dispose()
        {
            foreach (LevelPiece piece in _pieces)
            {
                piece.OnPiecePlaced -= HandlePiecePlaced;
            }
        }
    }
}