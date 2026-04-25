using DG.Tweening;
using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.LevelFinishProcessors.Water
{
	public class WaterPoolPiece : MonoBehaviour
	{
		[SerializeField] private SpriteRenderer _waterSprite;
		
		private void Awake()
		{
			Sequence anim = DOTween.Sequence();

			anim.Append(transform.DOScale(Vector3.one * 4, 4))
			    .Join(_waterSprite.DOColor(new Color(1, 1, 1, 0), 4))
			    .OnComplete(() => Destroy(gameObject));
		}
	}
}