using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.LevelFinishProcessors
{
	public abstract class LevelFinishProcessor : MonoBehaviour
	{
		[SerializeField] protected float _postDelay = 0.5f;
		[SerializeField] protected bool _waitForCompletion = true;
		
		public abstract UniTask ProcessLevelFinish();
	}
}