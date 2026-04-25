using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.SortAndDistribute
{
	public class DistributeTarget : MonoBehaviour
	{
		[SerializeField] private DistributablePiece _piece;
		[SerializeField] private Collider2D _areaCollider;
		[SerializeField] private Vector3 _revealDirection;
		[SerializeField] private float _animDuration = 0.5f;

		private Vector3 _originPos;
		private Vector3 _revealPos;
		private Sequence _revealSequence;
		private Sequence _hideSequence;
		private Sequence _rotationSequence;
		private CancellationTokenSource _animCancellation;

		private void Awake()
		{
			_animCancellation = new CancellationTokenSource();
			_originPos = transform.localPosition;
			_revealPos = _originPos + _revealDirection;
		}

		public void Reveal()
		{
			gameObject.SetActive(true);
			ClearAnimations();
			_revealSequence = DOTween.Sequence();
			_revealSequence.Append(transform.DOLocalMove(_revealPos, _animDuration));

			_rotationSequence = DOTween.Sequence();
			_rotationSequence.Append(transform.DOLocalRotate(new Vector3(0, 0, 10), 0.5f)
			                                  .SetLoops(Int32.MaxValue, LoopType.Yoyo));
		}

		public async UniTask Hide()
		{
			ClearAnimations();
			_hideSequence = DOTween.Sequence();
			_hideSequence.Append(transform.DOLocalMove(_originPos, _animDuration));
			await _hideSequence.ToUniTask()
			                   .AttachExternalCancellation(_animCancellation.Token)
			                   .SuppressCancellationThrow();
			
			if (_animCancellation.IsCancellationRequested)
				return;
			
			gameObject.SetActive(false);
		}

		private void ClearAnimations()
		{
			_animCancellation?.Cancel();
			_revealSequence?.Kill();
			_hideSequence?.Kill();
			_rotationSequence?.Kill();
			transform.localEulerAngles = Vector3.zero;
			_animCancellation = new CancellationTokenSource();
		}

		public bool CheckIfPieceCorrect(DistributablePiece piece)
		{
			if (_piece != piece)
				return false;
			
			Collider2D pieceCollider = piece.Collider2D;

			if (_areaCollider == null || pieceCollider == null)
			{
				Debug.LogWarning("Colliders are missing on either the area or the piece.");
				return false;
			}

			return _areaCollider.bounds.Intersects(pieceCollider.bounds);
		}
	}
}