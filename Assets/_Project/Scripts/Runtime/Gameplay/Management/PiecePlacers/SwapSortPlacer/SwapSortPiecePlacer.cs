using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.SwapSortPlacer
{
	public class SwapSortPiecePlacer : LevelPiecePlacer
	{
		[SerializeField] private SortingMode _sortingMode = SortingMode.Horizontal;

		private readonly List<SwappingPiece> _swappingPieces = new List<SwappingPiece>();
		private readonly List<Vector3> _positions = new List<Vector3>();
		
		private SwappingPiece _currentlyDraggedPiece;

		public override bool OverrideCompletion => true;

		public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
		{
			return placementInfo.Piece.GetComponent<SwappingPiece>().IsCorrect();
		}

		public override void RegisterPieces(IEnumerable<LevelPiece> pieces)
		{
			base.RegisterPieces(pieces);
			
			List<(SwappingPiece piece, Vector3 position)> piecesWithPositions = new List<(SwappingPiece, Vector3)>();
			
			foreach (LevelPiece piece in _pieces)
			{
				SwappingPiece swappingPiece = piece.GetComponent<SwappingPiece>();
				if (swappingPiece != null)
				{
					piecesWithPositions.Add((swappingPiece, swappingPiece.transform.localPosition));
				}
			}
			
			if (_sortingMode == SortingMode.Horizontal)
			{
				piecesWithPositions.Sort((a, b) => a.position.x.CompareTo(b.position.x));
			}
			else
			{
				piecesWithPositions.Sort((a, b) => b.position.y.CompareTo(a.position.y));
			}
			
			for (int i = 0; i < piecesWithPositions.Count; i++)
			{
				SwappingPiece swappingPiece = piecesWithPositions[i].piece;
				Vector3 position = piecesWithPositions[i].position;
				
				swappingPiece.Index = i;
				swappingPiece.Initialize(swappingPiece.GetComponent<LevelPiece>());
				_swappingPieces.Add(swappingPiece);
				_positions.Add(position);
				
				swappingPiece.GetComponent<LevelPiece>().OnPieceDragging += (pos) => HandlePieceDragging(swappingPiece, pos);
			}
		}

		public override UniTask HandlePiecePlacedInternal(PiecePlacementInfo placementInfo)
		{
			SwappingPiece draggedPiece = placementInfo.Piece.GetComponent<SwappingPiece>();
			if (draggedPiece != null && draggedPiece == _currentlyDraggedPiece)
			{
				draggedPiece.MoveToPosition(_positions[draggedPiece.Index]);
			}
			
			_currentlyDraggedPiece = null;

			TryInvokeAllPiecesCorrect();
			
			return UniTask.CompletedTask;
		}

		private void HandlePieceDragging(SwappingPiece draggedPiece, Vector3 position)
		{
			if (_currentlyDraggedPiece == null)
			{
				_currentlyDraggedPiece = draggedPiece;
			}

			if (_currentlyDraggedPiece != draggedPiece)
				return;
			
			int targetSlotIndex = FindClosestSlotIndex(position);
			
			if (targetSlotIndex == -1 || targetSlotIndex == draggedPiece.Index)
				return;
			
			int indexDiff = Mathf.Abs(targetSlotIndex - draggedPiece.Index);
			if (indexDiff == 1)
			{
				Vector3 targetSlotPosition = _positions[targetSlotIndex];
				Vector3 currentSlotPosition = _positions[draggedPiece.Index];
				
				bool shouldSwap;
				
				if (_sortingMode == SortingMode.Horizontal)
				{
					if (targetSlotIndex > draggedPiece.Index)
					{
						float midPoint = (currentSlotPosition.x + targetSlotPosition.x) / 2f;
						shouldSwap = position.x > midPoint;
					}
					else
					{
						float midPoint = (currentSlotPosition.x + targetSlotPosition.x) / 2f;
						shouldSwap = position.x < midPoint;
					}
				}
				else
				{
					if (targetSlotIndex > draggedPiece.Index)
					{
						float midPoint = (currentSlotPosition.y + targetSlotPosition.y) / 2f;
						shouldSwap = position.y < midPoint;
					}
					else
					{
						float midPoint = (currentSlotPosition.y + targetSlotPosition.y) / 2f;
						shouldSwap = position.y > midPoint;
					}
				}

				if (shouldSwap)
				{
					ShiftPiecesBetween(draggedPiece.Index, targetSlotIndex);
					draggedPiece.Index = targetSlotIndex;
				}
			}
		}

		private int FindClosestSlotIndex(Vector3 position)
		{
			float minDistance = float.MaxValue;
			int closestIndex = -1;

			for (int i = 0; i < _positions.Count; i++)
			{
				float distance = Vector3.Distance(_positions[i], position);
				if (distance < minDistance)
				{
					minDistance = distance;
					closestIndex = i;
				}
			}

			return closestIndex;
		}

		private void ShiftPiecesBetween(int fromIndex, int toIndex)
		{
			int start = Mathf.Min(fromIndex, toIndex);
			int end = Mathf.Max(fromIndex, toIndex);
			int direction = fromIndex < toIndex ? 1 : -1;
			
			List<SwappingPiece> piecesToShift = new List<SwappingPiece>();
			for (int i = start; i <= end; i++)
			{
				if (i == fromIndex)
					continue;

				SwappingPiece piece = _swappingPieces.FirstOrDefault(x => x.Index == i);
				if (piece != null)
				{
					piecesToShift.Add(piece);
				}
			}
			
			foreach (SwappingPiece piece in piecesToShift)
			{
				piece.Index -= direction;
				piece.MoveToPosition(_positions[piece.Index]);
			}
		}

		public override void Dispose()
		{
			base.Dispose();
			_swappingPieces.Clear();
			_positions.Clear();
		}
	}
}
