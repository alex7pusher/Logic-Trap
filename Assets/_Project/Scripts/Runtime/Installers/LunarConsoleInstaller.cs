using LunarConsolePlugin;
using SeekAndSort.Runtime.Utilities;
using UnityEngine;
using Zenject;

namespace SeekAndSort.Runtime.Installers
{
	[CreateAssetMenu(fileName = "LunarConsoleInstaller", menuName = ProjectUtils.ProjectName + "/Installers/Lunar Console Installer")]
	public class LunarConsoleInstaller : ScriptableObjectInstaller
	{
#if UNITY_EDITOR || DEVELOPMENT_BUILD
		[SerializeField] private LunarConsole _lunarConsole;
#endif

		public override void InstallBindings ()
		{
#if UNITY_EDITOR || DEVELOPMENT_BUILD
			GameObject consoleObject = Instantiate(_lunarConsole.gameObject);
#if UNITY_ANDROID
			// Add Android fix component to ensure console works on Android
			consoleObject.AddComponent<LunarConsoleAndroidFix>();
			Debug.Log("LUNAR CONSOLE ANDROID FIX ADDED");
#endif
#endif
		}
	}
}