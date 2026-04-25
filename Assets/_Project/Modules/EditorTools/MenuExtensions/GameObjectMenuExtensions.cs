using UnityEditor;
using UnityEngine;


namespace Modules.EditorTools.MenuExtensions
{
	public static class GameObjectMenuExtensions
	{
		[MenuItem("GameObject/Copy Path", false, 1000)]
		private static void CopyPath (MenuCommand command)
		{
			Transform transform = ((GameObject)command.context).transform;
			Transform root      = transform.root;

			string transformPath = AnimationUtility.CalculateTransformPath(transform, root);

			string fullPath = string.IsNullOrEmpty(transformPath)
				? $"{root.name}"
				: $"{root.name}/{transformPath}";

			EditorGUIUtility.systemCopyBuffer = fullPath;
			Debug.Log(fullPath);
		}
	}
}
