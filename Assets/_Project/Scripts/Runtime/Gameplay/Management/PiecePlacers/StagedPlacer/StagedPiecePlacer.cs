using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.StagedPlacer
{
    public class StagedPiecePlacer : LevelPiecePlacer
    {
        [SerializeField] private PiecesStage[] _stages;
        [SerializeField] private TMP_Text _stageText;
        
        private int _currentStageIndex = 0;
        
        private readonly List<PiecesStage> _completedStages = new();
        
        private PiecesStage CurrentStage => _stages[_currentStageIndex];
        private PiecesStage PrevStage => _stages[_currentStageIndex - 1];

        protected override UniTask InitializeInternal()
        {
            _stageText.text = CurrentStage.StageName;
            return UniTask.CompletedTask;
        }

        public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
        {
            PiecesStage completedStage = _completedStages
               .FirstOrDefault(x => x.Pieces.Contains(placementInfo.Piece));

            if (completedStage != null)
            {
                return true;
            }

            if (!CurrentStage.Pieces.Contains(placementInfo.Piece))
            {
                return false;
            }
            
            bool isPositionCorrect = placementInfo.GetDistanceToCorrectPosition() <= _snapping;
            bool isRotationCorrect = placementInfo.GetDistanceToCorrectRotation() <= 1;

            return isPositionCorrect && isRotationCorrect;
        }

        public override async UniTask HandlePiecePlacedInternal(PiecePlacementInfo placementInfo)
        {
            bool isCorrect = CheckIfCorrect(placementInfo);

            LevelPiece piece = placementInfo.Piece;
            CurrentStage.UnregisterPiece(piece);

            if (isCorrect)
            {
                await piece.SnapToPosition(placementInfo.CorrectPosition);
                piece.HandlePlacedCorrect().Forget();
                CurrentStage.RegisterPiece(piece);
            }
            else
            {
                piece.HandlePlacedIncorrect();
            }
            
            if (CurrentStage.IsCompleted)
            {
                HandleLevelCompleted();
            }
        }

        private void HandleLevelCompleted()
        {
            _completedStages.Add(CurrentStage);
            _currentStageIndex++;

            if (_currentStageIndex == _stages.Length)
            {
                _stageText.enabled = false;
            }
            else
            {
                PrevStage.Hide();
                _stageText.text = CurrentStage.StageName;
            }
        }
    }
}