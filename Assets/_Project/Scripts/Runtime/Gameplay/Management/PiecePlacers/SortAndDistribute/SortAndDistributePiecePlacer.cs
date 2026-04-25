using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.SortAndDistribute
{
	public class SortAndDistributePiecePlacer : LevelPiecePlacer, IGameplayCameraReceiver
	{
		[SerializeField] private GameObject _background; 
		[SerializeField] private DistributablePiece[] _piecesToDistribute;
		[SerializeField] private List<DistributeTarget> _targets;

		public override bool OverrideCompletion => true;

		public override event Action OnAllPiecesCorrect;

		public void ReceiveGameplayCamera(Camera gameplayCamera)
		{
			foreach (DistributablePiece piece in _piecesToDistribute)
			{
				piece.SetGameplayCamera(gameplayCamera);
			}
		}

		protected override UniTask InitializeInternal()
		{
			foreach (DistributablePiece piece in _piecesToDistribute)
			{
				piece.gameObject.SetActive(false);
			}
			return base.InitializeInternal();
		}

		public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
		{
			bool isPositionCorrect = placementInfo.GetDistanceToCorrectPosition() <= _snapping;
			bool isRotationCorrect = placementInfo.GetDistanceToCorrectRotation() <= 1;

			return isPositionCorrect && isRotationCorrect;
		}

		public override async UniTask HandlePiecePlacedInternal(PiecePlacementInfo placementInfo)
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

			bool isFirstStageCorrect = CheckIfAllPiecesCorrect();
			if (isFirstStageCorrect)
			{
				HandlePiecesPlaced();
			}
		}
		
		private bool CheckIfAllPiecesCorrect()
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

		private void HandlePiecesPlaced()
		{
			foreach (LevelPiece piece in _pieces)
			{
				piece.gameObject.SetActive(false);
			}
			
			_background.SetActive(false);
			
			foreach (DistributablePiece piece in _piecesToDistribute)
			{
				piece.gameObject.SetActive(true);
			}

			foreach (DistributablePiece distributablePiece in _piecesToDistribute)
			{
				distributablePiece.OnPointerClicked += HandleDistributablePieceClicked;
				distributablePiece.OnPiecePlaced += HandleDistributablePiecePlaced;
			}
		}

		private async void HandleDistributablePiecePlaced(DistributablePiece piece)
		{
			DistributeTarget correctTarget = null;
			
			List<UniTask> hideTasks = new();
			
			foreach (DistributeTarget target in _targets)
			{
				if (target.CheckIfPieceCorrect(piece))
				{
					piece.transform.SetParent(target.transform);
					correctTarget = target;
					continue;
				}
				hideTasks.Add(target.Hide());
			}

			if (correctTarget != null)
			{
				piece.OnPointerClicked -= HandleDistributablePieceClicked;
				piece.OnPiecePlaced -= HandleDistributablePiecePlaced;
				_targets.Remove(correctTarget);
			}

			await UniTask.WhenAll(hideTasks);
			
			if (correctTarget != null)
			{
				await UniTask.WaitForSeconds(0.25f);
				await correctTarget.Hide();
				
				piece.gameObject.SetActive(false);
			}
			
			if (_targets.Count == 0)
			{
				OnAllPiecesCorrect?.Invoke();
			}
		}

		private void HandleDistributablePieceClicked()
		{
			foreach (DistributeTarget target in _targets)
			{
				target.Reveal();
			}
		}
	}
}