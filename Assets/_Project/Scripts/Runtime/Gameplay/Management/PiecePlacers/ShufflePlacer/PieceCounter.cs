using System;
using System.Collections.Generic;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.ShufflePlacer
{
	public class PieceCounter : MonoBehaviour
	{
		[SerializeField] private int _requiredCount = 1;
		
		private readonly HashSet<ShuffledPiece> _pieces = new();
		
		public event Action OnAllPiecesRegistered;

		private void OnTriggerEnter2D(Collider2D other)
		{
			if (other.transform.parent.TryGetComponent(out ShuffledPiece piece))
			{
				_pieces.Add(piece);
			}
			
			if (_pieces.Count >= _requiredCount)
				OnAllPiecesRegistered?.Invoke();
		}
	}
}