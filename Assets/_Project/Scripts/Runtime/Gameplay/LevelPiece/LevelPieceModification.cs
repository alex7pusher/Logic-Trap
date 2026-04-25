using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay
{
	public abstract class LevelPieceModification : MonoBehaviour
	{
		protected LevelPiece LevelPiece { get; private set; }

		public void SetLevelPiece(LevelPiece levelPiece)
		{
			LevelPiece = levelPiece;
		}
		
		public virtual void OnAwake()
		{
			
		}
		
		public abstract void HandleCaught();
		public abstract void HandlePlacedIncorrect();
		public abstract UniTask HandleClicked();
	}
}