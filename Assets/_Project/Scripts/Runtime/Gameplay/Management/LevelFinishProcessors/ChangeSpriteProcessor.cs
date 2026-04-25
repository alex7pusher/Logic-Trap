using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.LevelFinishProcessors
{
	public class ChangeSpriteProcessor : LevelFinishProcessor
	{
		[SerializeField] private SpriteRenderer _renderer;
		[SerializeField] private Sprite _sprite;
		
		public override async UniTask ProcessLevelFinish()
		{
			_renderer.sprite = _sprite;
			
			if (_waitForCompletion)
			{
				await UniTask.WaitForSeconds(_postDelay);
			}
		}
	}
}