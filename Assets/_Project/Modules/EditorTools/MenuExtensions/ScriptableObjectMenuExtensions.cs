using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;


namespace Modules.EditorTools.MenuExtensions
{
	public static class ScriptableObjectMenuExtensions
	{
		[MenuItem("CONTEXT/ScriptableObject/Copy to Clipboard as JSON", false, 200)]
		private static void CopyToClipboardInspector (MenuCommand menuCommand)
		{
			ScriptableObject scriptableObject = menuCommand.context as ScriptableObject;

			CopyToClipboardAsJson(scriptableObject);
		}

		[MenuItem("Assets/Copy to Clipboard as JSON", false, 9999)]
		private static void CopyToClipboardProject ()
		{
			Object scriptableObject = Selection.activeObject;

			CopyToClipboardAsJson(scriptableObject);
		}

		[MenuItem("Assets/Copy to Clipboard as JSON", true)]
		private static bool ValidateCopyToClipboardProject ()
		{
			Object selectedObject = Selection.activeObject;
			return selectedObject is ScriptableObject;
		}

		private static void CopyToClipboardAsJson (Object selectedObject)
		{
			if (selectedObject is not ScriptableObject scriptableObject)
				return;

			string json = JsonConvert.SerializeObject(scriptableObject, Formatting.Indented);
			GUIUtility.systemCopyBuffer = json;
			Debug.Log($"Copied {scriptableObject.name} to clipboard as JSON.");
		}

		[MenuItem("CONTEXT/ScriptableObject/Populate from Clipboard", false, 200)]
		private static void PopulateFromClipboardInspector (MenuCommand menuCommand)
		{
			ScriptableObject scriptableObject = menuCommand.context as ScriptableObject;

			PopulateFromClipboard(scriptableObject);
		}

		[MenuItem("Assets/Populate from Clipboard", false, 9999)]
		private static void PopulateFromClipboardProject ()
		{
			Object scriptableObject = Selection.activeObject;

			PopulateFromClipboard(scriptableObject);
		}

		[MenuItem("Assets/Populate from Clipboard", true)]
		private static bool ValidatePopulateFromClipboardProject ()
		{
			Object selectedObject = Selection.activeObject;
			return selectedObject is ScriptableObject;
		}

		private static void PopulateFromClipboard (Object selectedObject)
		{
			if (selectedObject is not ScriptableObject scriptableObject)
				return;

			string json = GUIUtility.systemCopyBuffer;
			JsonConvert.PopulateObject(json, scriptableObject);
			EditorUtility.SetDirty(scriptableObject);
			Debug.Log($"Populated {scriptableObject.name} from clipboard.");
		}
	}
}
