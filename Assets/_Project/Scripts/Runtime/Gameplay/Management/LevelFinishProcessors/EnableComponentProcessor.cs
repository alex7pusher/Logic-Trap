using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.LevelFinishProcessors
{
	public class EnableComponentProcessor : LevelFinishProcessor
	{
		[SerializeField] private Behaviour[] _componentToEnable;
		[SerializeField] private bool _isActive;
		
		public override async UniTask ProcessLevelFinish()
		{
			foreach (Behaviour  objectToTurnOff in _componentToEnable)
			{
				objectToTurnOff.enabled = _isActive;
			}

			if (_waitForCompletion)
				await UniTask.WaitForSeconds(_postDelay);
		}
	}
}