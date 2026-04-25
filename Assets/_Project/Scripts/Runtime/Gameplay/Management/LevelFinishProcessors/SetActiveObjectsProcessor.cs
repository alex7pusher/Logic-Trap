using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;

namespace SeekAndSort.Runtime.Gameplay.Management.LevelFinishProcessors
{
	public class SetActiveObjectsProcessor : LevelFinishProcessor
	{
		[FormerlySerializedAs("_objectsToTurnOff"),SerializeField] private GameObject[] _objectsToSetActive;
		[SerializeField] private bool _isActive;
		
		public override async UniTask ProcessLevelFinish()
		{
			foreach (GameObject objectToTurnOff in _objectsToSetActive)
			{
				objectToTurnOff.SetActive(_isActive);
			}

			if (_waitForCompletion)
				await UniTask.WaitForSeconds(_postDelay);
		}
	}
}