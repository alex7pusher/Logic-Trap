using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.BasketBallPlacer
{
	public class BallsContainer : MonoBehaviour
	{
		[SerializeField] private Ball[] _balls;
		[SerializeField] private Vector3 _startPosition;

		private int _ballIndex;
		private bool _isBusy;
		
		private readonly Stack<Ball> _ballsPool = new();

		private void Awake()
		{
			foreach (Ball ball in _balls)
			{
				_ballsPool.Push(ball);
			}

			SetBallToStartPosition();
		}

		private void SetBallToStartPosition()
		{
			Ball ball = _balls[_ballIndex];
			
			ball.transform.position = _startPosition;
			ball.Rigidbody.linearVelocity = Vector3.zero;
			ball.Rigidbody.angularVelocity = Vector3.zero;
			ball.Rigidbody.useGravity = false;
		}

		public async void PushBall(Vector2 direction)
		{
			if (_isBusy)
				return;
			
			_isBusy = true;
			
			Ball ball = _balls[_ballIndex];
			ball.Rigidbody.useGravity = true;
			ball.Rigidbody.linearVelocity = Vector3.zero;

			direction *= 0.5f;
			ball.Rigidbody.AddForce(new Vector3(direction.x, direction.y, direction.y * 0.5f));

			_ballIndex++;
			if (_ballIndex >= _balls.Length)
				_ballIndex = 0;

			await UniTask.WaitForSeconds(0.6f);

			_isBusy = false;
			
			SetBallToStartPosition();
		}
	}
}