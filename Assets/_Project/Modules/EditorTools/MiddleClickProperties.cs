using UnityEditor;
using UnityEngine;


namespace Modules.EditorTools
{
	[InitializeOnLoad]
	public static class MiddleClickProperties
	{
		static MiddleClickProperties ()
		{
			EditorApplication.projectWindowItemOnGUI -= OnProjectWindowItemOnGUI;
			EditorApplication.projectWindowItemOnGUI += OnProjectWindowItemOnGUI;
		}

		private static void OnProjectWindowItemOnGUI (string guid, Rect selectionRect)
		{
			if (Event.current == null || Event.current.type != EventType.MouseDown || Event.current.button != 2)
			{
				return;
			}

			string assetPath = AssetDatabase.GUIDToAssetPath(guid);
			Object asset     = AssetDatabase.LoadAssetAtPath<Object>(assetPath);

			if (!asset || !selectionRect.Contains(Event.current.mousePosition))
			{
				return;
			}

			Event.current.Use();

			Object[] currentSelection = Selection.objects;

			Selection.objects = new[] { asset };
			EditorApplication.ExecuteMenuItem("Assets/Properties...");

			Selection.objects = currentSelection;
		}
	}
}
