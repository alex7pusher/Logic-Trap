using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.TimingPlacer
{
	public class TimingPiecePlacer : LevelPiecePlacer
	{
		[SerializeField] private TimingTapArea _tapArea;
		[SerializeField] private TimingHandler[] _timingHandlers;
		[SerializeField] private TapHandler[] _tapHandlers;
		[SerializeField] private float _lapTiming = 1;
		[SerializeField] private float _correctRange = 0.15f;

		private readonly CancellationTokenSource _cancellation = new();
		private float _timer;
		private float _normalizedProgress;
		private bool _isStopped;

		public override event Action OnAllPiecesCorrect;

		protected override UniTask InitializeInternal()
		{
			UpdateTimer().Forget();
			_tapArea.OnClicked += HandleClicked;
			return base.InitializeInternal();
		}

		public override bool CheckIfCorrect(PiecePlacementInfo placementInfo)
		{
			return false;
		}

		private void Update()
		{
			if (_isStopped)
				return;
			
			_timer += Time.deltaTime;
		}

		private void HandleClicked()
		{
			if (_isStopped)
				return;
			
			float range = _correctRange * 0.5f;
			const float average = 0.5f;
			bool isCorrect = _normalizedProgress > average - range && _normalizedProgress < average + range;


			foreach (TapHandler tapHandler in _tapHandlers)
			{
				tapHandler.HandleTap(isCorrect);
			}
			
			if (isCorrect)
			{
				_isStopped = true;
				OnAllPiecesCorrect?.Invoke();
				return;
			}
			
			Stop().Forget();
		}

		private async UniTask Stop()
		{
			_isStopped = true;
			await UniTask.WaitForSeconds(1.1f);
			_isStopped = false;
		}

		private async UniTask UpdateTimer()
		{
			while (!_cancellation.IsCancellationRequested)
			{
				await UniTask.Yield(PlayerLoopTiming.Update, _cancellation.Token);
				
				if (_isStopped)
					continue;
				
				float pingPong = Mathf.PingPong(_timer, _lapTiming);
				_normalizedProgress = pingPong / _lapTiming;
				foreach (TimingHandler handler in _timingHandlers)
				{
					handler.SetProgress(_normalizedProgress);
				}
			}
		}

		private void OnDestroy()
		{
			_cancellation.Cancel();
			_tapArea.OnClicked -= HandleClicked;
		}
	}
}