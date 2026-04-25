using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.TimingPlacer
{
	public abstract class TimingHandler : MonoBehaviour
	{
		public abstract void SetProgress(float progress);
	}
}