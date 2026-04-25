using ScreenshotCapture.Editor;
using UnityEditor;
using UnityEngine;

namespace Modules.ScreenshotCapture.Editor
{
	public class ScreenshotSettingsWindow : EditorWindow
	{
		private string _savePath;
		
		[MenuItem("Tools/Screenshot Settings")]
		public static void ShowWindow()
		{
			ScreenshotSettingsWindow window = GetWindow<ScreenshotSettingsWindow>("Screenshot Settings");
			window.minSize = new Vector2(400, 200);
		}
		
		private void OnEnable()
		{
			_savePath = ScreenshotSettings.Instance.SavePath;
		}
		
		private void OnGUI()
		{
			EditorGUILayout.Space(10);
			EditorGUILayout.LabelField("Screenshot Settings", EditorStyles.boldLabel);
			EditorGUILayout.Space(5);
			
			// РџСѓС‚СЊ СЃРѕС…СЂР°РЅРµРЅРёСЏ
			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField("Save Path:", GUILayout.Width(80));
			_savePath = EditorGUILayout.TextField(_savePath);
			
			if (GUILayout.Button("Browse", GUILayout.Width(70)))
			{
				string selectedPath = EditorUtility.OpenFolderPanel("Select Screenshot Folder", _savePath, "");
				if (!string.IsNullOrEmpty(selectedPath))
				{
					_savePath = SavePathUtils.AbsoluteToRelativePath(selectedPath);
				}
			}
			EditorGUILayout.EndHorizontal();
			
			EditorGUILayout.Space(5);
			
			if (GUILayout.Button("Save Settings"))
			{
				ScreenshotSettings.Instance.SetSavePath(_savePath);
				EditorUtility.DisplayDialog("Success", "Screenshot settings saved!", "OK");
			}
			
			EditorGUILayout.Space(10);
			EditorGUILayout.LabelField("Hotkey Information", EditorStyles.boldLabel);
			EditorGUILayout.HelpBox("Press Alt+S to take a screenshot during gameplay.", MessageType.Info);
		}
	}
}
