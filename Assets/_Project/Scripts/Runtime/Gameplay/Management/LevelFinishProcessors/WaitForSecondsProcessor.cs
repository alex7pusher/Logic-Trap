using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.LevelFinishProcessors
{
	public class WaitForSecondsProcessor : LevelFinishProcessor
	{
		[SerializeField] private float _delay = 1f;
		
		public override async UniTask ProcessLevelFinish()
		{
			await UniTask.WaitForSeconds(_delay);
		}
	}
}