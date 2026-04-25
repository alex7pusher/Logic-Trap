using UnityEditor;
using UnityEngine;

namespace Modules.ScreenshotCapture.Editor
{
	public class ScreenshotSettings : ScriptableObject
	{
		private const string SettingsPath = "Assets/_Project/Configs/Screenshots/ScreenshotSettings.asset";
		private const string DefaultPath = "Screenshots";
		
		[SerializeField] private string _savePath = DefaultPath;
		[SerializeField] private bool _useLevelName;
		
		public string SavePath => _savePath;
		public bool UseLevelName => _useLevelName;
		
		private static ScreenshotSettings _instance;
		
		public static ScreenshotSettings Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = AssetDatabase.LoadAssetAtPath<ScreenshotSettings>(SettingsPath);
					
					if (_instance == null)
					{
						_instance = CreateInstance<ScreenshotSettings>();
						_instance._savePath = DefaultPath;
						
						string directory = System.IO.Path.GetDirectoryName(SettingsPath);
						if (!System.IO.Directory.Exists(directory))
						{
							System.IO.Directory.CreateDirectory(directory);
						}
						
						AssetDatabase.CreateAsset(_instance, SettingsPath);
						AssetDatabase.SaveAssets();
					}
				}
				
				return _instance;
			}
		}
		
		public void SetSavePath(string path)
		{
			_savePath = path;
			EditorUtility.SetDirty(this);
			AssetDatabase.SaveAssets();
		}
	}
}

