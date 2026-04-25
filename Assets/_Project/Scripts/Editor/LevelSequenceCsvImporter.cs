using System.Collections.Generic;
using System.IO;
using SeekAndSort.Runtime.Gameplay;
using SeekAndSort.Runtime.LevelManagement;
using UnityEditor;
using UnityEngine;

namespace SeekAndSort.Editor
{
	public class LevelSequenceCsvImporter : EditorWindow
	{
		private LevelSequence _targetSequence;
		private TextAsset _csvFile;
		private string _levelsFolderPath = "Assets/_Project/Levels";
		private Vector2 _scrollPosition;
		
		private readonly List<string> _parsedLevelIds = new List<string>();
		private readonly List<LevelAsset> _foundLevels = new List<LevelAsset>();
		private readonly List<string> _notFoundIds = new List<string>();
		
		private bool _isParsed = false;
		private bool _showResults = false;

		[MenuItem("Seek and Sort/Level Sequence CSV Importer")]
		public static void ShowWindow()
		{
			LevelSequenceCsvImporter window = GetWindow<LevelSequenceCsvImporter>("CSV Level Importer");
			window.Show();
		}

		private void OnGUI()
		{
			GUILayout.Label("Level Sequence CSV Importer", EditorStyles.boldLabel);
			EditorGUILayout.Space();

			// Target LevelSequence field
			EditorGUILayout.LabelField("Target Level Sequence", EditorStyles.boldLabel);
			LevelSequence newSequence = (LevelSequence)EditorGUILayout.ObjectField(
				"Level Sequence",
				_targetSequence,
				typeof(LevelSequence),
				false
			);
			
			if (newSequence != _targetSequence)
			{
				_targetSequence = newSequence;
				ResetParsing();
			}

			EditorGUILayout.Space();

			// CSV file field
			EditorGUILayout.LabelField("CSV File", EditorStyles.boldLabel);
			TextAsset newCsvFile = (TextAsset)EditorGUILayout.ObjectField(
				"CSV File",
				_csvFile,
				typeof(TextAsset),
				false
			);
			
			if (newCsvFile != _csvFile)
			{
				_csvFile = newCsvFile;
				ResetParsing();
			}

			EditorGUILayout.Space();

			// Levels folder path
			EditorGUILayout.LabelField("Levels Search Folder", EditorStyles.boldLabel);
			EditorGUILayout.BeginHorizontal();
			string newPath = EditorGUILayout.TextField("Folder Path", _levelsFolderPath);
			if (newPath != _levelsFolderPath)
			{
				_levelsFolderPath = newPath;
				ResetParsing();
			}
			
			if (GUILayout.Button("Browse", GUILayout.Width(70)))
			{
				string selectedPath = EditorUtility.OpenFolderPanel("Select Levels Folder", "Assets", "");
				if (!string.IsNullOrEmpty(selectedPath))
				{
					string relativePath = FileUtil.GetProjectRelativePath(selectedPath);
					if (!string.IsNullOrEmpty(relativePath))
					{
						_levelsFolderPath = relativePath;
						ResetParsing();
					}
					else
					{
						EditorUtility.DisplayDialog("Error", "Please select a folder within the project.", "OK");
					}
				}
			}
			EditorGUILayout.EndHorizontal();

			EditorGUILayout.Space();
			EditorGUILayout.Space();

			// Parse button
			GUI.enabled = _csvFile != null && _targetSequence != null && !string.IsNullOrEmpty(_levelsFolderPath);
			if (GUILayout.Button("Parse CSV and Find Levels", GUILayout.Height(30)))
			{
				ParseCSVAndFindLevels();
			}
			GUI.enabled = true;

			EditorGUILayout.Space();
			
			if (GUILayout.Button("Apply to Level Sequence", GUILayout.Height(30)))
			{
				ApplyToLevelSequence();
			}

			// Show results
			if (_isParsed && _showResults)
			{
				DrawResults();
			}

			EditorGUILayout.Space();

			// Apply button
			GUI.enabled = _foundLevels.Count > 0 && _targetSequence != null;
			
			
			GUI.enabled = true;
		}

		private void ResetParsing()
		{
			_isParsed = false;
			_showResults = false;
			_parsedLevelIds.Clear();
			_foundLevels.Clear();
			_notFoundIds.Clear();
		}

		private void ParseCSVAndFindLevels()
		{
			ResetParsing();

			if (_csvFile == null)
			{
				EditorUtility.DisplayDialog("Error", "Please select a CSV file.", "OK");
				return;
			}

			// Parse CSV
			string csvContent = _csvFile.text;
			string[] lines = csvContent.Split('\n');

			foreach (string line in lines)
			{
				string trimmedLine = line.Trim();
				if (string.IsNullOrEmpty(trimmedLine))
					continue;

				// Split by comma or semicolon
				string[] values = trimmedLine.Split(',', ';');
				
				foreach (string value in values)
				{
					string trimmedValue = value.Trim();
					if (!string.IsNullOrEmpty(trimmedValue))
					{
						_parsedLevelIds.Add(trimmedValue);
					}
				}
			}

			if (_parsedLevelIds.Count == 0)
			{
				EditorUtility.DisplayDialog("Error", "No level IDs found in CSV file.", "OK");
				return;
			}

			// Find levels
			FindLevelsInFolder();

			_isParsed = true;
			_showResults = true;
		}

		private void FindLevelsInFolder()
		{
			if (!Directory.Exists(_levelsFolderPath))
			{
				EditorUtility.DisplayDialog("Error", $"Folder does not exist: {_levelsFolderPath}", "OK");
				return;
			}

			// Get all prefabs in the folder (including subfolders)
			string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { _levelsFolderPath });
			
			Dictionary<string, LevelAsset> levelAssetsById = new Dictionary<string, LevelAsset>();

			foreach (string guid in prefabGuids)
			{
				string assetPath = AssetDatabase.GUIDToAssetPath(guid);
				GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
				
				if (prefab != null)
				{
					LevelAsset levelAsset = prefab.GetComponent<LevelAsset>();
					if (levelAsset != null)
					{
						string levelId = levelAsset.Id;
						levelAssetsById[levelId] = levelAsset;
					}
				}
			}

			// Match level IDs with found assets
			foreach (string levelId in _parsedLevelIds)
			{
				if (levelAssetsById.ContainsKey(levelId))
				{
					_foundLevels.Add(levelAssetsById[levelId]);
				}
				else
				{
					_notFoundIds.Add(levelId);
				}
			}
		}

		private void DrawResults()
		{
			EditorGUILayout.LabelField("Results", EditorStyles.boldLabel);
			
			_scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition, GUILayout.Height(300));

			// Show found levels
			EditorGUILayout.LabelField($"Found Levels ({_foundLevels.Count})", EditorStyles.boldLabel);
			foreach (LevelAsset levelAsset in _foundLevels)
			{
				EditorGUILayout.BeginHorizontal();
				EditorGUILayout.ObjectField(levelAsset, typeof(LevelAsset), false);
				EditorGUILayout.EndHorizontal();
			}

			EditorGUILayout.Space();

			// Show not found IDs
			if (_notFoundIds.Count > 0)
			{
				EditorGUILayout.LabelField($"Not Found IDs ({_notFoundIds.Count})", EditorStyles.boldLabel);
				GUI.color = Color.red;
				foreach (string notFoundId in _notFoundIds)
				{
					EditorGUILayout.LabelField($"- {notFoundId}");
				}
				GUI.color = Color.white;
			}

			EditorGUILayout.EndScrollView();
		}

		private void ApplyToLevelSequence()
		{
			if (_targetSequence == null)
			{
				EditorUtility.DisplayDialog("Error", "No target LevelSequence selected.", "OK");
				return;
			}

			if (_foundLevels.Count == 0)
			{
				EditorUtility.DisplayDialog("Error", "No levels to apply.", "OK");
				return;
			}

			Undo.RecordObject(_targetSequence, "Update Level Sequence from CSV");

			SerializedObject serializedObject = new SerializedObject(_targetSequence);
			SerializedProperty levelAssetsProperty = serializedObject.FindProperty("_levelAssets");

			levelAssetsProperty.ClearArray();
			
			for (int i = 0; i < _foundLevels.Count; i++)
			{
				levelAssetsProperty.InsertArrayElementAtIndex(i);
				SerializedProperty element = levelAssetsProperty.GetArrayElementAtIndex(i);
				element.objectReferenceValue = _foundLevels[i];
			}

			serializedObject.ApplyModifiedProperties();
			EditorUtility.SetDirty(_targetSequence);
			AssetDatabase.SaveAssets();

			EditorUtility.DisplayDialog(
				"Success",
				$"Successfully added {_foundLevels.Count} levels to {_targetSequence.name}",
				"OK"
			);
		}
	}
}

