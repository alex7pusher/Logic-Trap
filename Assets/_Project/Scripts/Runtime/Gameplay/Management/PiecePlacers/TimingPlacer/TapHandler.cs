using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.TimingPlacer
{
	public abstract class TapHandler : MonoBehaviour
	{
		public abstract void HandleTap(bool isCorrect);
	}
}