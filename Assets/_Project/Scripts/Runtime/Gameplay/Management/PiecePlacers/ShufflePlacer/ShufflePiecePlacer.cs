using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.Common;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.ShufflePlacer
{
	public class ShufflePiecePlacer : LevelPiecePlacer
	{
		[SerializeField] private HoldArea _holdArea;
		[SerializeField] private Transform _shakeTarget;
		[SerializeField] private PieceCounter _pieceCounter;

		public override bool OverrideCompletion => true;
		
		public override event Action OnAllPiecesCorrect;

		protected override UniTask InitializeInternal()
		{
			_holdArea.OnHoldCompleted += Shake;
			_pieceCounter.OnAllPiecesRegistered += () => OnAllPiecesCorrect?.Invoke();
			return base.InitializeInternal();
		}

		private void Shake()
		{
			_shakeTarget.DOShakePosition(0.7f, new Vector3(50, 50, 0));
		}

		public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
		{
			throw new NotImplementedException();
		}
	}
}