using System;
using JetBrains.Annotations;
using LunarConsolePlugin;
using Modules.Segmentation.Core;
using SeekAndSort.Runtime.PersistentData;
using Unity.Services.Authentication;
using UnityEngine;
using Zenject;


namespace PieceOfArt.Runtime.Cheats
{
	[UsedImplicitly]
	public class ConsoleCheatService : IInitializable, IDisposable
	{
		private readonly CheatsInfoPopup      _infoPopupPrefab;
		private readonly IRemoteConfig        _remoteConfig;
		private readonly UserData             _userData;

		public ConsoleCheatService (
			IRemoteConfig remoteConfig,
			UserData userData
		)
		{
			_remoteConfig         = remoteConfig;
			_userData             = userData;
		}

		public void Initialize ()
		{
			LunarConsole.RegisterAction("MAX Mediation Debugger",    ShowMaxSdkDebugger);
			LunarConsole.RegisterAction("Clear Authorization Data",  ClearAuthorizationData);
			LunarConsole.RegisterAction("Clear Remote Config Cache", _remoteConfig.ClearCache);
			LunarConsole.RegisterAction("Clear Progress Cache",      ClearProgress);
		}

		private void ClearProgress ()
		{
			_userData.Reset();

			#if UNITY_ANDROID && !UNITY_EDITOR
			// Utilities.NativeAndroidPopup.ShowMessage("User Data cleared. Please restart the app.");
			#else
			Debug.LogWarning("User Data cleared. Please restart the app.");
			#endif
		}

		private static void ShowMaxSdkDebugger ()
		{
			// ReSharper disable once AccessToStaticMemberViaDerivedType
			MaxSdk.ShowMediationDebugger();
		}

		private static void ClearAuthorizationData ()
		{
			IAuthenticationService authenticationService = null;

			try
			{
				authenticationService = AuthenticationService.Instance;
			} catch (Exception)
			{
				Debug.LogWarning("Authentication service is not initialized.");
			}

			if (authenticationService != null)
			{
				authenticationService.SignOut(true);

				Debug.LogWarning("Signed Out. Please restart the app.");

				#if UNITY_ANDROID && !UNITY_EDITOR
				Application.Quit();
				#endif

				#if UNITY_EDITOR
				UnityEditor.EditorApplication.isPlaying = false;
				#endif
			}
		}

		public void Dispose ()
		{
			LunarConsole.UnregisterAllActions(this);
		}
	}
}
