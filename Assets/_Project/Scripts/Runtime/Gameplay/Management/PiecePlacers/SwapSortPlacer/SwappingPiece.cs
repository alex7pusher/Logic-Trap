using DG.Tweening;
using SeekAndSort.Runtime.Gameplay;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.SwapSortPlacer
{
	public class SwappingPiece : MonoBehaviour
	{
		[SerializeField] private int _correctIndex;
		
		private LevelPiece _levelPiece;
		private Sequence _moveSequence;

		public int Index { get; set; }
		public LevelPiece LevelPiece => _levelPiece;

		public void Initialize(LevelPiece levelPiece)
		{
			_levelPiece = levelPiece;
		}

		public void MoveToPosition(Vector3 position)
		{
			_moveSequence?.Kill();
			_moveSequence = DOTween.Sequence();
			_moveSequence.Append(transform.DOLocalMove(position, 0.3f));
		}

		public bool IsCorrect()
		{
			return Index == _correctIndex;
		}
	}
}