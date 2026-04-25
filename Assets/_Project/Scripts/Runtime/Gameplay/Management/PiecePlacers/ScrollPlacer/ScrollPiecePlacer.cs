using System;
using Cysharp.Threading.Tasks;
using SeekAndSort.Runtime.Gameplay.Management.LevelFinishProcessors;
using SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.Common;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.ScrollPlacer
{
	public class ScrollPiecePlacer : LevelPiecePlacer
	{
		[SerializeField] private ScrollArea _scrollArea;
		[SerializeField] private SpriteRenderer[] _tilingSprites;
		[SerializeField] private ScrollHandler[] _scrollHandlers;
		[SerializeField] private SnapType _scrollSnapType;
		[SerializeField] private float _finishScrollValue = 100;
		[SerializeField] private bool _checkPositiveValues;
		[SerializeField] private bool _completeOnLastSprite;
		
		private bool _isCompleted;
		
		private float _scrolledDistance;
		
		public override event Action OnAllPiecesCorrect;

		protected override UniTask InitializeInternal()
		{
			_scrollArea.OnDragged += HandleDragged;

			// Подписываемся на событие достижения последнего спрайта
			foreach (ScrollHandler handler in _scrollHandlers)
			{
				if (handler is ChangeSpriteHandler spriteHandler)
				{
					spriteHandler.OnLastSpriteReached += HandleLastSpriteReached;
				}
			}

			return base.InitializeInternal();
		}

		public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
		{
			return Mathf.Abs(_scrolledDistance) > _finishScrollValue;
		}

		private async void HandleDragged(Vector2 offset)
		{
			if (_isCompleted)
				return;
			
			if (offset.y < 0 && _checkPositiveValues)
				return;
			
			if (offset.y > 0 && !_checkPositiveValues)
				return;
			
			foreach (SpriteRenderer tilingSprite in _tilingSprites)
			{
				tilingSprite.size = new Vector2(tilingSprite.size.x, tilingSprite.size.y - offset.y);
				tilingSprite.transform.position -= Vector3.down * (offset.y / 2);
			}
			
			foreach (ScrollHandler scrollHandler in _scrollHandlers)
			{
				scrollHandler.SetProgress(_scrolledDistance / _finishScrollValue);
			}

			switch (_scrollSnapType)
			{
				case SnapType.AllAxes:
					_scrolledDistance += Mathf.Abs(offset.x) + Mathf.Abs(offset.y);
					break;
				case SnapType.OnlyX:
					_scrolledDistance += Mathf.Abs(offset.x);
					break;
				case SnapType.OnlyY:
					_scrolledDistance += Mathf.Abs(offset.y);
					break;
			}

			// This old completion logic is now overridden by OnLastSpriteReached
			if (!_completeOnLastSprite && Mathf.Abs(_scrolledDistance) > _finishScrollValue)
			{
				await FinishProcessors();
				
				_isCompleted = true;
				OnAllPiecesCorrect?.Invoke();
			}
		}

		private async void HandleLastSpriteReached()
		{
			if (_isCompleted)
				return;
			
			if (!_completeOnLastSprite)
				return;

			await FinishProcessors();

			_isCompleted = true;
			OnAllPiecesCorrect?.Invoke();
		}

		public override void Dispose()
		{
			base.Dispose();

			// Отписываемся от событий
			foreach (ScrollHandler handler in _scrollHandlers)
			{
				if (handler is ChangeSpriteHandler spriteHandler)
				{
					spriteHandler.OnLastSpriteReached -= HandleLastSpriteReached;
				}
			}
		}
	}
}
