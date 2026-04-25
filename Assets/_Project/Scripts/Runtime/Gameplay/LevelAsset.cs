using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using SeekAndSort.Runtime.Gameplay.Management.LevelFinishProcessors;
using SeekAndSort.Runtime.Gameplay.Management.PiecePlacers;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay
{
	public class LevelAsset : MonoBehaviour
	{
		[field: SerializeField] public string Id { get; private set; }
		[SerializeField] private LevelPiece[] _pieces;
		[SerializeField] private LevelFinishProcessor[] _finishProcessors;
		[SerializeField] private bool         _hasColor;
		[SerializeField] private Color        _backgroundColor;
		[SerializeField] private LevelPiecePlacer _levelPiecePlacer;
		[SerializeField] private bool        _is3D;
		[SerializeField] private bool        _hasZeroPosition;
		[SerializeField] private Camera      _customCamera;
		private Camera _gameplayCamera;

		public IReadOnlyList<LevelPiece> AllPieces => _pieces;
		public LevelPiecePlacer LevelPiecePlacer => _levelPiecePlacer;
		public bool Is3D => _is3D;
		public bool HasZeroPosition => _hasZeroPosition;

#if UNITY_EDITOR
		public void SetupId()
		{
			Id = gameObject.name;
		}
#endif
		
		public void Setup(float yBannerOffset)
		{
			foreach (LevelPiece levelPiece in _pieces)
			{
				levelPiece.OnAwake();
			}

			_levelPiecePlacer.SetupInitial();

			if (_levelPiecePlacer is IBannerOffsetReceiver bannerOffsetReceiver)
			{
				bannerOffsetReceiver.ReceiveBannerOffset(yBannerOffset);
			}
			
			if (LevelPiecePlacer is IGameplayCameraReceiver gameplayCameraReceiver)
			{
				gameplayCameraReceiver.ReceiveGameplayCamera(_gameplayCamera);
			}
			
			_levelPiecePlacer.RegisterPieces(_pieces);
			_levelPiecePlacer.Initialize();
		}

		public void SetPieces(IEnumerable<LevelPiece> pieces)
		{
			_pieces = pieces.ToArray();
		}

		public void SetBgColor(Color color)
		{
			_hasColor = true;
			_backgroundColor = new Color(color.r, color.g, color.b, 1);
		}

		public void SetGameplayCamera(Camera gameplayCamera)
		{
			_gameplayCamera = gameplayCamera;
			if (_customCamera != null)
			{
				// gameplayCamera.gameObject.SetActive(false);
				_customCamera.gameObject.SetActive(true);
				gameplayCamera = _customCamera;
			}

			foreach (LevelPiece piece in _pieces)
			{
				piece.SetGameplayCamera(gameplayCamera);
			}
		}

		public bool TryGetBgColor(out Color color)
		{
			if (_hasColor)
			{
				color = _backgroundColor;
				return true;
			}

			color = default;
			return false;
		}

		public async UniTask ProcessLevelFinish()
		{
			foreach (LevelFinishProcessor processor in _finishProcessors)
			{
				await processor.ProcessLevelFinish();
			}
		}
	}
}