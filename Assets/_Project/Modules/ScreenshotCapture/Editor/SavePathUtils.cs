using System.IO;
using UnityEngine;

namespace ScreenshotCapture.Editor
{
	public static class SavePathUtils
	{
		public static string AbsoluteToRelativePath(string absolutePath)
		{
			if (string.IsNullOrEmpty(absolutePath))
			{
				Debug.LogError("Путь не может быть пустым");
				return absolutePath;
			}
        
			try
			{
				string projectPath = Application.dataPath.Replace("/Assets", "");
				
				string normalizedAbsolute = Path.GetFullPath(absolutePath).Replace("\\", "/");
				string normalizedProject = Path.GetFullPath(projectPath).Replace("\\", "/");
            
				if (!normalizedAbsolute.StartsWith(normalizedProject))
				{
					Debug.LogWarning($"Путь '{absolutePath}' находится вне проекта Unity");
					return absolutePath;
				}
            
				string relativePath = normalizedAbsolute.Substring(normalizedProject.Length);
            
				if (relativePath.StartsWith("/"))
				{
					relativePath = relativePath.Substring(1);
				}
            
				return relativePath;
			}
			catch (System.Exception e)
			{
				Debug.LogError($"Ошибка при преобразовании пути: {e.Message}");
				return absolutePath;
			}
		}
	}
}