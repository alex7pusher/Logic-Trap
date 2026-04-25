using UnityEditor;
using UnityEngine;

namespace SeekAndSort.Editor.Windows
{
	public class LevelExtractorWindow : EditorWindow
	{
		[MenuItem("Seek and Sort/Level Extractor")]
        public static void CheckMeshes()
        {
            GetWindow<LevelExtractorWindow>("Validate random meshes");
        }
        
        private void OnGUI ()
        {
            using (new GUILayout.VerticalScope())
            {
                Rect dropArea = GUILayoutUtility.GetRect(0, 0, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

                GUI.Box(
                    dropArea,
                    "Drop level Psd here",
                    new GUIStyle(EditorStyles.helpBox) { alignment = TextAnchor.MiddleCenter }
                );

                Event @event = Event.current;

                switch (@event.type)
                {
                    case EventType.DragUpdated:
                    case EventType.DragPerform:
                        if (dropArea.Contains(@event.mousePosition))
                        {
                            OnDrag(@event);
                            Event.current.Use();
                        }

                        break;
                }
            }
        }

        private void OnDrag (Event @event)
        {
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

            if (@event.type != EventType.DragPerform)
            {
                return;
            }

            DragAndDrop.AcceptDrag();

            Object[] draggedAssets = DragAndDrop.objectReferences;

            if (draggedAssets.Length != 1)
            {
                Debug.LogError("This field accepts one asset only.");
                return;
            }

            if (draggedAssets[0] == null)
            {
                return;
            }
            
            string directory = AssetDatabase.GetAssetPath(draggedAssets[0]);

            LevelExtractor.ExtractLevel(draggedAssets[0] as GameObject, directory);
            // LevelPreparer.PrepareLevel(draggedAssets[0] as GameObject, directory);
            // SpritesExtractor.Extract(draggedAssets[0] as GameObject, directory);
        }
	}
}