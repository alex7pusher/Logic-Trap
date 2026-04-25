using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.TimingPlacer
{
	public class AnimationTapHandler : TapHandler
	{
		[SerializeField] private Animator _animator;
		
		private readonly int _correctId = Animator.StringToHash("Correct");
		private readonly int _failId = Animator.StringToHash("Fail");
		
		public override void HandleTap(bool isCorrect)
		{
			int animation = isCorrect ? _correctId : _failId;
			
			_animator.SetTrigger(animation);
		}
	}
}