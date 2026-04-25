using UnityEngine;


namespace Modules.UISystem
{
	public class ScreenReference : MonoBehaviour
	{
		private void Start ()
		{
			Debug.LogWarning($"Derelict Screen Reference: {GetHierarchyPath()}");

			Destroy(gameObject);
		}

		private string GetHierarchyPath ()
		{
			Transform currentTransform = transform;

			string path = currentTransform.name;

			while (currentTransform.parent != null)
			{
				currentTransform = currentTransform.parent;

				path = currentTransform.name + "/" + path;
			}

			return path;
		}
	}
}
