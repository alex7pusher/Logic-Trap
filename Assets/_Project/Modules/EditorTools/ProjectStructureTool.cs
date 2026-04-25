using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;


namespace Modules.EditorTools
{
	[UsedImplicitly]
	public static class ProjectStructureTool
	{
		private static string ProductName => PlayerSettings.productName;

		[MenuItem("Tools/Create Project Structure")]
		public static void CreateProjectStructure ()
		{
			bool dialogResult = EditorUtility.DisplayDialog(
				"Create Project Structure",
				$"Do you want to create default project structure for {ProductName} project?",
				"Yes",
				"No"
			);

			if (dialogResult == false)
				return;

			string[] folders = {
				"Assets/_Project/Configs",
				"Assets/_Project/Editor",
				"Assets/_Project/Installers",
				"Assets/_Project/Media",
				"Assets/_Project/Media/Animations",
				"Assets/_Project/Media/Audio",
				"Assets/_Project/Media/Audio/Music",
				"Assets/_Project/Media/Audio/SFX",
				"Assets/_Project/Media/Fonts",
				"Assets/_Project/Media/Icons",
				"Assets/_Project/Media/Materials",
				"Assets/_Project/Media/Models",
				"Assets/_Project/Media/Shaders",
				"Assets/_Project/Media/Sprites",
				"Assets/_Project/Media/Textures",
				"Assets/_Project/Prefabs",
				"Assets/_Project/Prefabs/Dialogs",
				"Assets/_Project/Prefabs/Gameplay",
				"Assets/_Project/Prefabs/Screens",
				"Assets/_Project/Resources",
				"Assets/_Project/Scenes",
				"Assets/_Project/Scenes/Editor",
				"Assets/_Project/Scripts",
				"Assets/_Project/Scripts/Editor",
				"Assets/_Project/Scripts/Runtime",
				"Assets/_Project/Scripts/Runtime/Bootstrap",
				"Assets/_Project/Scripts/Runtime/Configs",
				"Assets/_Project/Scripts/Runtime/Dialogs",
				"Assets/_Project/Scripts/Runtime/Gameplay",
				"Assets/_Project/Scripts/Runtime/Installers",
				"Assets/_Project/Scripts/Runtime/Screens",
			};

			foreach (string folder in folders.Where(static folder => Directory.Exists(folder) == false))
				Directory.CreateDirectory(folder);

			string assemblyName = Regex.Replace(ProductName, "[ ]", string.Empty);

			CreateAssemblyDefinition(
				$"Assets/_Project/Scripts/Runtime/{assemblyName}.Runtime.asmdef",
				$"{assemblyName}.Runtime",
				$"{assemblyName}.Runtime"
			);

			CreateAssemblyDefinition(
				$"Assets/_Project/Scripts/Editor/{assemblyName}.Editor.asmdef",
				$"{assemblyName}.Editor",
				$"{assemblyName}.Editor",
				"Editor"
			);

			AssetDatabase.Refresh();
		}

		private static void CreateAssemblyDefinition (string path, string name, string rootNamespace, params string[] includePlatforms)
		{
			string assemblyJson = JsonUtility.ToJson(new AssemblyDefinitionData {
				name             = name,
				rootNamespace    = rootNamespace,
				references       = new string[] {},
				includePlatforms = includePlatforms,
				excludePlatforms = new string[] {}
			}, prettyPrint: true);

			File.WriteAllText(path, assemblyJson);
		}

		private sealed class AssemblyDefinitionData
		{
			// ReSharper disable NotAccessedField.Local
			// ReSharper disable UnusedMember.Local
			public string   name;
			public string   rootNamespace;
			public string[] references;
			public string[] includePlatforms;
			public string[] excludePlatforms;
			#pragma warning disable CS0414 // Field is assigned but its value is never used
			public bool     allowUnsafeCode       = false;
			public bool     overrideReferences    = false;
			public string[] precompiledReferences = {};
			public bool     autoReferenced        = true;
			public string[] defineConstraints     = {};
			public string[] versionDefines        = {};
			public bool     noEngineReferences    = false;
			#pragma warning restore CS0414 // Field is assigned but its value is never used
			// ReSharper restore UnusedMember.Local
			// ReSharper restore NotAccessedField.Local
		}
	}
}
