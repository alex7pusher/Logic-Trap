using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.OrigamiPlacer
{
	public class OrigamiPiece : MonoBehaviour
	{
		private const float RotationDuration = 0.5f;
		
		[field: SerializeField] public bool ShouldBeBeforeOtherPiece { get; private set; }
		[field: SerializeField] public OrigamiPiece OtherPiece { get; private set; }
		
		[SerializeField] private Transform _additionalPiece;
		[SerializeField] private Vector3 _additionalRotation;
		[SerializeField] private bool _useDoubleRotation;
		[SerializeField] private Vector3 _secondAdditionalRotation;
		[SerializeField] private bool _canAddPositionY;
		
		private bool _isPlaced;
		private bool _isBlocked;
		private Sequence _rotationSequence;
		private Vector3 _startPosition;

		public event Action<OrigamiPiece> OnBeforePieceClicked;
		public event Action<OrigamiPiece> OnPieceClicked;


		private void Awake()
		{
			_startPosition = transform.position;
		}

		private void OnMouseDown()
		{
			if (_isBlocked)
				return;
			
			if (_isPlaced)
				return;

			_isPlaced = true;
			
			Rotate().Forget();
		}
		
		public async UniTask BlockClicking()
		{
			_isBlocked = true;
			await UniTask.WaitForSeconds(RotationDuration);
			_isBlocked = false;
		}

		private async UniTaskVoid Rotate()
		{
			OnBeforePieceClicked?.Invoke(this);
			
			float rotationDuration = _useDoubleRotation ? RotationDuration * 0.5f : RotationDuration;
			
			_rotationSequence = DOTween.Sequence().SetAutoKill(false);
			_rotationSequence.Append(transform.DOLocalRotate(transform.localEulerAngles + _additionalRotation,
			                                                rotationDuration));
			
			if (_useDoubleRotation)
			{
				_rotationSequence.Append(transform.DOLocalRotate(transform.localEulerAngles + _secondAdditionalRotation,
				                                                rotationDuration));
			}
			
			if (_additionalPiece != null)
			{
				_rotationSequence.Join(_additionalPiece
					                     .DOLocalRotate(_additionalPiece.localEulerAngles + _additionalRotation,
					                                    rotationDuration));
			}
			
			await _rotationSequence.AsyncWaitForCompletion();
			
			OnPieceClicked?.Invoke(this);
		}
		
		public bool TryAddPositionY(float offset)
		{
			if (!_canAddPositionY)
				return false;
			
			Vector3 position = transform.localPosition;
			position.y += offset;
			transform.localPosition = position;
			return true;
		}

		public async UniTask Reset()
		{
			_rotationSequence.PlayBackwards();
			await UniTask.WaitForSeconds(RotationDuration);
			transform.position = _startPosition;
			_isPlaced = false;
		}
	}
}