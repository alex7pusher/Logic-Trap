using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.LevelFinishProcessors.Water
{
	public class WaterPool : LevelFinishProcessor
	{
		[SerializeField] private WaterPoolPiece _piece;
		
		private bool _isStopped;

		private void Awake()
		{
			SpawnAsync().Forget();
		}

		private async UniTask SpawnAsync()
		{
			while (!_isStopped)
			{
				Instantiate(_piece, transform.position, Quaternion.identity, transform);
				await UniTask.Delay(TimeSpan.FromSeconds(1f));
			}
		}

		public override async UniTask ProcessLevelFinish()
		{
			_isStopped = true;
			await UniTask.Delay(TimeSpan.FromSeconds(1f));
		}
	}
}