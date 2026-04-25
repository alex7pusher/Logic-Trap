using System;
using Cysharp.Threading.Tasks;
using SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.Common;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.BasketBallPlacer
{
	public class BasketBallPiecePlacer : LevelPiecePlacer
	{
		[SerializeField] private SwipeArea _swipeArea;
		[SerializeField] private BallsContainer _ballsContainer;
		[SerializeField] private TargetBasket _targetBasket;

		public override event Action OnAllPiecesCorrect;

		protected override UniTask InitializeInternal()
		{
			_swipeArea.OnSwiped += HandleSwipe;
			_targetBasket.OnScored += () => OnAllPiecesCorrect?.Invoke();
			
			return base.InitializeInternal();
		}

		private void HandleSwipe(Vector2 direction)
		{
			_ballsContainer.PushBall(direction);
		}

		public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
		{
			return false;
		}

		private void OnDestroy()
		{
			_swipeArea.OnSwiped -= HandleSwipe;
		}
	}
}