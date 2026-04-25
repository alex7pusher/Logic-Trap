using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.OrigamiPlacer
{
	public class OrigamiPiecePlacer : LevelPiecePlacer
	{
		[SerializeField] private OrigamiPiece[] _origamiPieces;
		[SerializeField] private Transform _origamiRoot;

		private float _yPos = 0.001f;

		private readonly List<OrigamiPiece> _clickedPieces = new();

		public override bool OverrideCompletion => true;
		public override event Action OnAllPiecesCorrect;

		protected override UniTask InitializeInternal()
		{
			foreach (OrigamiPiece origamiPiece in _origamiPieces)
			{
				origamiPiece.OnPieceClicked += HandlePieceClicked;
				origamiPiece.OnBeforePieceClicked += BlockPieces;
			}
			return base.InitializeInternal();
		}

		private void BlockPieces(OrigamiPiece piece)
		{
			if (piece.TryAddPositionY(_yPos))
			{
				_yPos += 0.001f;
			}
			
			foreach (OrigamiPiece origamiPiece in _origamiPieces)
			{
				origamiPiece.BlockClicking().Forget();
			}
		}

		private void HandlePieceClicked(OrigamiPiece piece)
		{
			_clickedPieces.Add(piece);
			
			if (_clickedPieces.Count == _origamiPieces.Length)
			{
				bool isCorrect = CheckIfCorrect();
				
				if (isCorrect)
				{
					OnAllPiecesCorrect?.Invoke();
				}
				else
				{
					ResetPieces().Forget();
				}
			}
		}
		
		private async UniTaskVoid ResetPieces()
		{
			_yPos = 0.001f;
			_clickedPieces.Clear();
			
			Sequence shakeSequence = DOTween.Sequence();
			await shakeSequence.Append(_origamiRoot
			                          .DOMoveX(_origamiRoot.position.x + 0.15f, 0.1f)
			                          .SetLoops(4, LoopType.Yoyo))
								.AsyncWaitForCompletion();
			
			foreach (OrigamiPiece origamiPiece in _origamiPieces)
			{
				// await UniTask.Delay(TimeSpan.FromSeconds(1f));
				await origamiPiece.Reset();
			}
		}

		private bool CheckIfCorrect()
		{
			bool isCorrect = true;
				
			int count = _clickedPieces.Count;
                
			for (int i = 0; i < count; i++)
			{
				OrigamiPiece clickedPiece = _clickedPieces[i];
					
				if (clickedPiece.ShouldBeBeforeOtherPiece)
				{
					if (i == count - 1)
					{
						isCorrect = false;
						break;
					}
						
					bool pieceFound = false;

					for (int j = i; j < count; j++)
					{
						if (clickedPiece.OtherPiece == _clickedPieces[j])
						{
							pieceFound = true;
							break;
						}
					}
						
					isCorrect = pieceFound;
				}
			}

			return isCorrect;
		}

		public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
		{
			throw new NotImplementedException();
		}

		public override void Dispose()
		{
			foreach (OrigamiPiece origamiPiece in _origamiPieces)
			{
				origamiPiece.OnPieceClicked -= HandlePieceClicked;
				origamiPiece.OnBeforePieceClicked -= BlockPieces;
			}
		}
	}
}