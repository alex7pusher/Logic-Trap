using UnityEngine;

namespace SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.ScrollPlacer
{
	public abstract class ScrollHandler : MonoBehaviour
	{
		public abstract void SetProgress(float progress);
	}
}