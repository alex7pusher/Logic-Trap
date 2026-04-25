using UnityEngine;

namespace SeekAndSort.Runtime.Utilities
{
	public class HideInProductionBuild : MonoBehaviour
	{
		private void Start ()
		{
			if (Debug.isDebugBuild)
				return;

			gameObject.SetActive(false);
		}
	}
}
