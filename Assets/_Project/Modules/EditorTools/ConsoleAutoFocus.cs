using UnityEditor;
using UnityEngine;


namespace Modules.EditorTools
{
	[InitializeOnLoad]
	public class ConsoleAutoFocus
	{
		private const  string PREF_KEY = "ConsoleAutoFocusEnabled";
		private const  string MenuItem = "Tools/Console Auto-Focus";
		private static bool   _autoFocusEnabled;

		static ConsoleAutoFocus ()
		{
			_autoFocusEnabled = EditorPrefs.GetBool(PREF_KEY, false);

			Application.logMessageReceived += HandleLog;
		}

		private static void HandleLog (string logString, string stackTrace, LogType type)
		{
			if (_autoFocusEnabled == false || EditorApplication.isPlaying == false)
				return;

			if (type is LogType.Error or LogType.Exception or LogType.Assert)
				BringConsoleToFront();
		}

		private static void BringConsoleToFront ()
		{
			System.Type  consoleWindowType = typeof(EditorWindow).Assembly.GetType("UnityEditor.ConsoleWindow");
			EditorWindow consoleWindow     = EditorWindow.GetWindow(consoleWindowType);
			consoleWindow.Focus();
		}

		[MenuItem(MenuItem)]
		public static void ToggleAutoFocus ()
		{
			_autoFocusEnabled = !_autoFocusEnabled;

			EditorPrefs.SetBool(PREF_KEY, _autoFocusEnabled);
		}

		[MenuItem(MenuItem, true)]
		public static bool ValidateToggleAutoFocus ()
		{
			Menu.SetChecked(MenuItem, _autoFocusEnabled);

			return true;
		}
	}
}
