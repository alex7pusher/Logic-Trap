using UnityEditor;
using UnityEngine;


namespace Modules.EditorTools.MenuExtensions
{
	public class ComponentMenuExtensions : MonoBehaviour
	{
		[MenuItem("CONTEXT/Component/Extract Component As Child", false, 510)]
		private static void ExtractComponentAsChild (MenuCommand menuCommand)
		{
			Component component = menuCommand.context as Component;

			if (component == null)
			{
				Debug.LogError("ExtractComponent: Selected item is not a Component.");
				return;
			}

			GameObject newChild = new GameObject(component.GetType().Name);

			Undo.RegisterCreatedObjectUndo(newChild, "Extract Component");

			newChild.transform.SetParent(component.transform, false);
			newChild.transform.SetAsLastSibling();

			UnityEditorInternal.ComponentUtility.CopyComponent(component);

			if (UnityEditorInternal.ComponentUtility.PasteComponentAsNew(newChild))
			{
				Undo.DestroyObjectImmediate(component);
			} else
			{
				Debug.LogError("Failed to extract component.");
				Undo.DestroyObjectImmediate(newChild);
			}
		}
	}
}
