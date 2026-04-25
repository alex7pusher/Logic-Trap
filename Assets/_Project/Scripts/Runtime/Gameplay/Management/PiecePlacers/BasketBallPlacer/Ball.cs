using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.BasketBallPlacer
{
	public class Ball : MonoBehaviour
	{
		[SerializeField] private Rigidbody _rigidbody;

		public Rigidbody Rigidbody => _rigidbody;
	}
}