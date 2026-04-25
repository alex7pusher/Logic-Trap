using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay
{
	public class RotateIfWrongModification : LevelPieceModification
	{
		public override void HandleCaught()
		{
			
		}

		public override void HandlePlacedIncorrect()
		{
			transform.Rotate(new Vector3(0, 0, 15f));
		}

		public override UniTask HandleClicked()
		{
			return UniTask.CompletedTask;
		}
	}
}