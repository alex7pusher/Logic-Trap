using System.IO;
using SeekAndSort.Runtime.Gameplay;
using SeekAndSort.Runtime.Gameplay.Management.PiecePlacers.FlowerShelfPlacer;
using UnityEditor;
using UnityEngine;

namespace SeekAndSort.Editor.Windows
{
	public class FlowerShelfLevelCreatorWindow : EditorWindow
	{
		private string _levelId = "Level_f_0001";
		private Object _targetFolder;
		private GameObject _shelfPrefab;
		private int _shelfCount = 5;

		[MenuItem("Seek and Sort/Create Flower Shelf Level")]
		public static void ShowWindow()
		{
			FlowerShelfLevelCreatorWindow window = GetWindow<FlowerShelfLevelCreatorWindow>("Flower Shelf Level Creator");
			window.minSize = new Vector2(400, 300);
			window.Show();
		}

		private void OnGUI()
		{
			EditorGUILayout.Space(10);
			EditorGUILayout.LabelField("Flower Shelf Level Creator", EditorStyles.boldLabel);
			EditorGUILayout.Space(10);

			// Level ID
			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField("Level ID:", GUILayout.Width(100));
			_levelId = EditorGUILayout.TextField(_levelId);
			EditorGUILayout.EndHorizontal();

			EditorGUILayout.Space(5);

			// Target Folder
			EditorGUILayout.LabelField("Target Folder (Drag & Drop):", EditorStyles.boldLabel);
			Rect dropArea = GUILayoutUtility.GetRect(0, 50, GUILayout.ExpandWidth(true));
			GUI.Box(dropArea, _targetFolder != null ? AssetDatabase.GetAssetPath(_targetFolder) : "Drag folder here...");

			Event evt = Event.current;
			if (dropArea.Contains(evt.mousePosition))
			{
				if (evt.type == EventType.DragUpdated || evt.type == EventType.DragPerform)
				{
					DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

					if (evt.type == EventType.DragPerform)
					{
						DragAndDrop.AcceptDrag();

						foreach (Object draggedObject in DragAndDrop.objectReferences)
						{
							string path = AssetDatabase.GetAssetPath(draggedObject);
							if (AssetDatabase.IsValidFolder(path))
							{
								_targetFolder = draggedObject;
								break;
							}
						}
					}

					evt.Use();
				}
			}

			if (_targetFolder != null)
			{
				EditorGUILayout.HelpBox($"Selected: {AssetDatabase.GetAssetPath(_targetFolder)}", MessageType.Info);
			}

			EditorGUILayout.Space(10);

			// Shelf Prefab
			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField("Shelf Prefab:", GUILayout.Width(100));
			_shelfPrefab = (GameObject)EditorGUILayout.ObjectField(_shelfPrefab, typeof(GameObject), false);
			EditorGUILayout.EndHorizontal();

			EditorGUILayout.Space(5);

			// Shelf Count
			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField("Shelf Count:", GUILayout.Width(100));
			_shelfCount = EditorGUILayout.IntField(_shelfCount, GUILayout.Width(50));
			EditorGUILayout.EndHorizontal();

			EditorGUILayout.Space(20);

			// Validation
			bool canCreate = !string.IsNullOrEmpty(_levelId) && _targetFolder != null && _shelfPrefab != null && _shelfCount > 0;

			GUI.enabled = canCreate;
			if (GUILayout.Button("Create Level", GUILayout.Height(40)))
			{
				CreateLevel();
			}
			GUI.enabled = true;

			if (!canCreate)
			{
				EditorGUILayout.Space(10);
				EditorGUILayout.HelpBox("Please fill all fields:\n- Level ID\n- Target Folder\n- Shelf Prefab\n- Shelf Count (> 0)", MessageType.Warning);
			}
		}

	private void CreateLevel()
	{
		string targetFolderPath = AssetDatabase.GetAssetPath(_targetFolder);

		// Create level folder
		string levelFolderPath = Path.Combine(targetFolderPath, _levelId).Replace("\\", "/");
		if (!AssetDatabase.IsValidFolder(levelFolderPath))
		{
			string guid = AssetDatabase.CreateFolder(targetFolderPath, _levelId);
			levelFolderPath = AssetDatabase.GUIDToAssetPath(guid);
		}

		// Create level prefab hierarchy
		GameObject levelRoot = new GameObject(_levelId);
		levelRoot.transform.position = Vector3.zero;

		// Add LevelAsset component
		LevelAsset levelAsset = levelRoot.AddComponent<LevelAsset>();

		// Set level ID in LevelAsset using SerializedObject
		SerializedObject levelAssetSO = new SerializedObject(levelAsset);
		SerializedProperty idProperty = levelAssetSO.FindProperty("<Id>k__BackingField");
		if (idProperty != null)
		{
			idProperty.stringValue = _levelId;
		}
		else
		{
			Debug.LogWarning("Could not find Id property, trying alternative method");
		}

		// Add FlowerShelfPiecePlacer
		FlowerShelfPiecePlacer piecePlacer = levelRoot.AddComponent<FlowerShelfPiecePlacer>();

		// Add FlowerShelfLayoutManager
		FlowerShelfLayoutManager layoutManager = levelRoot.AddComponent<FlowerShelfLayoutManager>();

		// Link LevelAsset to PiecePlacer
		SerializedProperty levelPlacerProperty = levelAssetSO.FindProperty("_levelPiecePlacer");
		if (levelPlacerProperty != null)
		{
			levelPlacerProperty.objectReferenceValue = piecePlacer;
		}
		levelAssetSO.ApplyModifiedProperties();

		// Create Shelves container
		GameObject shelvesContainer = new GameObject("Shelves");
		shelvesContainer.transform.SetParent(levelRoot.transform);
		shelvesContainer.transform.localPosition = Vector3.zero;

		// Instantiate shelves
		for (int i = 0; i < _shelfCount; i++)
		{
			GameObject shelfInstance = (GameObject)PrefabUtility.InstantiatePrefab(_shelfPrefab, shelvesContainer.transform);
			shelfInstance.name = $"Shelf_{i:D2}";
			shelfInstance.transform.localPosition = new Vector3(0, i * 500f, 0); // Temporary spacing
		}

		// Collect all shelves
		FlowerShelf[] shelves = shelvesContainer.GetComponentsInChildren<FlowerShelf>();
		
		// Setup PiecePlacer components using SerializedObject
		SerializedObject placerSO = new SerializedObject(piecePlacer);
		SerializedProperty layoutManagerProperty = placerSO.FindProperty("_layoutManager");
		if (layoutManagerProperty != null)
		{
			layoutManagerProperty.objectReferenceValue = layoutManager;
		}
		
		// Setup shelves in PiecePlacer
		SerializedProperty placerShelvesProperty = placerSO.FindProperty("_shelves");
		if (placerShelvesProperty != null && placerShelvesProperty.isArray)
		{
			placerShelvesProperty.ClearArray();
			for (int i = 0; i < shelves.Length; i++)
			{
				placerShelvesProperty.InsertArrayElementAtIndex(i);
				placerShelvesProperty.GetArrayElementAtIndex(i).objectReferenceValue = shelves[i];
			}
			Debug.Log($"Setup {shelves.Length} shelves in FlowerShelfPiecePlacer");
		}
		placerSO.ApplyModifiedProperties();

		// Setup LayoutManager shelves
		SerializedObject layoutManagerSO = new SerializedObject(layoutManager);
		SerializedProperty layoutShelvesProperty = layoutManagerSO.FindProperty("_shelves");
		if (layoutShelvesProperty != null && layoutShelvesProperty.isArray)
		{
			layoutShelvesProperty.ClearArray();
			for (int i = 0; i < shelves.Length; i++)
			{
				layoutShelvesProperty.InsertArrayElementAtIndex(i);
				layoutShelvesProperty.GetArrayElementAtIndex(i).objectReferenceValue = shelves[i];
			}
			Debug.Log($"Setup {shelves.Length} shelves in FlowerShelfLayoutManager");
		}
		layoutManagerSO.ApplyModifiedProperties();

		// Save as prefab
		string prefabPath = Path.Combine(levelFolderPath, $"{_levelId}.prefab").Replace("\\", "/");
		GameObject prefab = PrefabUtility.SaveAsPrefabAsset(levelRoot, prefabPath);

		// Cleanup temporary GameObject
		DestroyImmediate(levelRoot);

		// Refresh and select
		AssetDatabase.SaveAssets();
		AssetDatabase.Refresh();

		EditorUtility.DisplayDialog("Success", $"Level '{_levelId}' created successfully!\n\nLocation: {levelFolderPath}", "OK");

		// Select created prefab
		Selection.activeObject = prefab;
		EditorGUIUtility.PingObject(prefab);

		Debug.Log($"<color=green>Level '{_levelId}' created at: {levelFolderPath}</color>");
	}
	}
}

