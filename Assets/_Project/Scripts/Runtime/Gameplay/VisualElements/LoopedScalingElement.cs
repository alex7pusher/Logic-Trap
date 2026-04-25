using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.VisualElements
{
	public class LoopedScalingElement : MonoBehaviour
	{
		[SerializeField] private Vector3 _endScale = Vector3.one;
		[SerializeField] private float _duration = 1;
		[SerializeField] private float _preDelay = 0;

		private void Awake()
		{
			Play().Forget();
		}

		private async UniTaskVoid Play()
		{
			await UniTask.WaitForSeconds(_preDelay);
			transform.DOScale(_endScale, _duration)
			         .SetLoops(-1, LoopType.Yoyo)
			         .SetEase(Ease.InOutSine);
		}
	}
}