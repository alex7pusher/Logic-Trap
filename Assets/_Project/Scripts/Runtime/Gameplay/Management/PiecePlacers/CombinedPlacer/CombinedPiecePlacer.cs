using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.CombinedPlacer
{
	public class CombinedPiecePlacer : LevelPiecePlacer
	{
		[SerializeField] private LevelPiecePlacer[] _placers;
		
		private int _currentPlacerIndex;

		public override bool OverrideCompletion => true;

		public override event Action OnAllPiecesCorrect;

		public override void RegisterPieces(IEnumerable<LevelPiece> pieces)
		{
			IEnumerable<LevelPiece> levelPieces = pieces as LevelPiece[] ?? pieces.ToArray();
			base.RegisterPieces(levelPieces);
			foreach (LevelPiecePlacer placer in _placers)
			{
				placer.RegisterPieces(levelPieces);
			}
		}

		protected override UniTask InitializeInternal()
		{
			_placers[_currentPlacerIndex].OnAllPiecesCorrect += HandleCurrentPlacerCompleted;
			_placers[_currentPlacerIndex].Initialize();
			
			return base.InitializeInternal();
		}

		public override void SetSnapping(float snapping)
		{
			base.SetSnapping(snapping);

			foreach (LevelPiecePlacer placer in _placers)
			{
				placer.SetSnapping(snapping);
			}
		}

		private void HandleCurrentPlacerCompleted()
		{
			_placers[_currentPlacerIndex].OnAllPiecesCorrect -= HandleCurrentPlacerCompleted;

			_currentPlacerIndex++;
			
			if (_currentPlacerIndex >= _placers.Length)
			{
				OnAllPiecesCorrect?.Invoke();
				return;
			}
			
			_placers[_currentPlacerIndex].OnAllPiecesCorrect += HandleCurrentPlacerCompleted;
			_placers[_currentPlacerIndex].Initialize();
		}

		public override async UniTask HandlePiecePlacedInternal(PiecePlacementInfo placementInfo)
		{
			await _placers[_currentPlacerIndex].HandlePiecePlacedInternal(placementInfo);
		}

		public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
		{
			if (_placers[_currentPlacerIndex].OverrideCompletion)
			{
				return _placers[_currentPlacerIndex].CheckIfCorrect(placementInfo);
			}

			throw new NotImplementedException();
		}
	}
}