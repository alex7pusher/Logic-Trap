using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using SeekAndSort.Runtime.Gameplay.Hints;
using UnityEditor;
using UnityEngine;

namespace SeekAndSort.Editor.Windows
{
	/// <summary>
	///     Редакторское окно для автоматического заполнения HintsConfig на основе спрайтов в папке
	/// </summary>
	public class HintsConfigPopulatorWindow : EditorWindow
	{
		private string _folderPath = "";
		private readonly List<ParsedHintInfo> _parsedHints = new();
		private Vector2 _scrollPosition;
		private bool _showPreview;
		private DefaultAsset _sourceFolder;
		private HintsConfig _targetConfig;

		[MenuItem("Seek and Sort/Hints Config Populator")]
		public static void ShowWindow()
		{
			HintsConfigPopulatorWindow window = GetWindow<HintsConfigPopulatorWindow>("Hints Config Populator");
			window.minSize = new Vector2(400, 300);
			window.Show();
		}

		private void OnGUI()
		{
			EditorGUILayout.Space(10);
			EditorGUILayout.LabelField("Hints Config Populator", EditorStyles.boldLabel);
			EditorGUILayout.HelpBox(
			                        "Это окно автоматически заполнит HintsConfig спрайтами из папки.\n\n" +
			                        "Паттерн имени файла: Level_XXXX_N\n" +
			                        "где XXXX - ID уровня, N - номер подсказки\n",
			                        MessageType.Info
			                       );
			EditorGUILayout.Space(10);

			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField("Target Config:", GUILayout.Width(100));
			_targetConfig = (HintsConfig)EditorGUILayout.ObjectField(_targetConfig, typeof(HintsConfig), false);
			EditorGUILayout.EndHorizontal();

			EditorGUILayout.Space(5);

			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField("Source Folder:", GUILayout.Width(100));

			DefaultAsset newFolder =
				(DefaultAsset)EditorGUILayout.ObjectField(_sourceFolder, typeof(DefaultAsset), false);
			if (newFolder != _sourceFolder)
			{
				_sourceFolder = newFolder;
				if (_sourceFolder != null)
				{
					_folderPath = AssetDatabase.GetAssetPath(_sourceFolder);
					if (!Directory.Exists(_folderPath))
					{
						Debug.LogWarning("Выбранный объект не является папкой!");
						_sourceFolder = null;
						_folderPath = "";
					}
				}
				else
				{
					_folderPath = "";
				}
			}

			EditorGUILayout.EndHorizontal();

			if (!string.IsNullOrEmpty(_folderPath))
			{
				EditorGUILayout.LabelField($"Path: {_folderPath}", EditorStyles.miniLabel);
			}

			EditorGUILayout.Space(10);

			GUI.enabled = _sourceFolder != null && !string.IsNullOrEmpty(_folderPath);
			if (GUILayout.Button("Scan Folder", GUILayout.Height(30)))
			{
				ScanFolder();
			}

			GUI.enabled = true;

			EditorGUILayout.Space(10);

			// Предпросмотр найденных спрайтов
			if (_parsedHints.Count > 0)
			{
				_showPreview = EditorGUILayout.Foldout(_showPreview, $"Found {_parsedHints.Count} sprites:");

				if (_showPreview)
				{
					_scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition, GUILayout.Height(200));

					Dictionary<string, List<ParsedHintInfo>> groupedByLevel = _parsedHints
					                                                         .GroupBy(h => h.LevelId)
					                                                         .ToDictionary(g => g.Key,
						                                                          g => g.OrderBy(h => h.HintIndex)
							                                                         .ToList());

					foreach (KeyValuePair<string, List<ParsedHintInfo>> levelGroup in
					         groupedByLevel.OrderBy(kvp => kvp.Key))
					{
						EditorGUILayout.LabelField($"Level: {levelGroup.Key} ({levelGroup.Value.Count} hints)",
						                           EditorStyles.boldLabel);

						foreach (ParsedHintInfo hint in levelGroup.Value)
						{
							EditorGUILayout.BeginHorizontal();
							EditorGUILayout.LabelField($"  Hint {hint.HintIndex}:", GUILayout.Width(80));
							EditorGUILayout.ObjectField(hint.Sprite, typeof(Sprite), false, GUILayout.Width(200));
							EditorGUILayout.LabelField(hint.FileName, EditorStyles.miniLabel);
							EditorGUILayout.EndHorizontal();
						}

						EditorGUILayout.Space(5);
					}

					EditorGUILayout.EndScrollView();
				}

				EditorGUILayout.Space(10);

				// Кнопка применения
				GUI.enabled = _targetConfig != null;
				if (GUILayout.Button("Apply to Config", GUILayout.Height(40)))
				{
					ApplyToConfig();
				}

				GUI.enabled = true;
			}
		}

		private void ScanFolder()
		{
			_parsedHints.Clear();

			if (string.IsNullOrEmpty(_folderPath))
			{
				Debug.LogError("Folder path is empty!");
				return;
			}

			// Ищем все файлы спрайтов в папке
			string[] assetGuids = AssetDatabase.FindAssets("t:Sprite", new[] { _folderPath });

			Debug.Log($"Found {assetGuids.Length} sprites in folder: {_folderPath}");

			// Паттерн для парсинга имени файла: Level_XXXX_N
			// где XXXX - ID уровня (любые символы до последнего подчеркивания)
			// N - номер подсказки (число после последнего подчеркивания)
			Regex pattern = new(@"^(.+)_(\d+)$", RegexOptions.IgnoreCase);

			foreach (string guid in assetGuids)
			{
				string assetPath = AssetDatabase.GUIDToAssetPath(guid);
				Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);

				if (sprite == null)
				{
					continue;
				}

				string fileName = Path.GetFileNameWithoutExtension(assetPath);
				Match match = pattern.Match(fileName);

				if (match.Success)
				{
					string levelId = match.Groups[1].Value;
					if (int.TryParse(match.Groups[2].Value, out int hintIndex))
					{
						_parsedHints.Add(new ParsedHintInfo
						{
							LevelId = levelId,
							HintIndex = hintIndex,
							Sprite = sprite,
							FileName = fileName
						});
					}
					else
					{
						Debug.LogWarning($"Could not parse hint index from file: {fileName}");
					}
				}
				else
				{
					Debug.LogWarning($"File name does not match pattern (LevelID_N): {fileName}");
				}
			}

			if (_parsedHints.Count == 0)
			{
				Debug.LogWarning("No sprites matching the pattern were found!");
			}
			else
			{
				Debug.Log($"Successfully parsed {_parsedHints.Count} sprites");
			}
		}

		private void ApplyToConfig()
		{
			if (_targetConfig == null)
			{
				Debug.LogError("Target config is not assigned!");
				return;
			}

			if (_parsedHints.Count == 0)
			{
				Debug.LogError("No parsed hints to apply!");
				return;
			}

			// Группируем спрайты по уровням
			Dictionary<string, List<ParsedHintInfo>> groupedByLevel = _parsedHints
			                                                         .GroupBy(h => h.LevelId)
			                                                         .ToDictionary(g => g.Key,
				                                                          g => g.OrderBy(h => h.HintIndex)
					                                                         .ToList());

			List<LevelHintData> levelHintsList = new();

			// Создаем новые LevelHintData для каждого уровня
			foreach (KeyValuePair<string, List<ParsedHintInfo>> levelGroup in groupedByLevel.OrderBy(kvp => kvp.Key))
			{
				LevelHintData levelHintData
					= new(levelGroup.Key, levelGroup.Value.Select(h => h.Sprite).ToArray());

				levelHintsList.Add(levelHintData);
			}

			_targetConfig.SetHints(levelHintsList);

			EditorUtility.SetDirty(_targetConfig);
			AssetDatabase.SaveAssets();

			Debug.Log($"Successfully applied {groupedByLevel.Count} levels to HintsConfig!");
			EditorUtility.DisplayDialog("Success",
			                            $"Successfully applied {groupedByLevel.Count} levels with {_parsedHints.Count} total hints to HintsConfig!",
			                            "OK");
		}

		private class ParsedHintInfo
		{
			public string FileName;
			public int HintIndex;
			public string LevelId;
			public Sprite Sprite;
		}
	}
}