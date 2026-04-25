using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;


namespace Modules.EditorTools
{
	[PublicAPI]
	public static class SceneViewNotification
	{
		public static void Show (string message, float duration)
		{
			GUIContent content = new GUIContent(message);
			SceneView.lastActiveSceneView.ShowNotification(content, duration);
		}
	}
}
