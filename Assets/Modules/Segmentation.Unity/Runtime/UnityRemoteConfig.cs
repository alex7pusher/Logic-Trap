using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Segmentation.Core;
using Modules.Segmentation.Unity.Attributes;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Unity.Services.Authentication;
using Unity.Services.RemoteConfig;
using UnityEngine;


namespace Modules.Segmentation.Unity
{
	[UsedImplicitly]
	internal class UnityRemoteConfig : IRemoteConfig
	{
		private readonly RemoteConfigService _service = RemoteConfigService.Instance;

		private readonly EnvironmentId _environmentId;

		private bool _isInitialized;

		internal UnityRemoteConfig (EnvironmentId environmentId)
		{
			_environmentId = environmentId;
		}

		public async UniTask InitializeAsync (CancellationToken cancellationToken)
		{
			if (!AuthenticationService.Instance.IsSignedIn)
			{
				try
				{
					await AuthenticationService.Instance.SignInAnonymouslyAsync();
				} catch (Exception)
				{
					// discard
				}
			}

			await UniTask.SwitchToMainThread();
		}

		public async UniTask FetchAsync (CancellationToken cancellationToken)
		{
			_service.SetEnvironmentID(_environmentId.Value);
			_service.SetCustomUserID(AuthenticationService.Instance.PlayerId);

			_service.FetchCompleted += HandleFetchCompleted;

			try
			{
				await _service.FetchConfigsAsync(new userAttributes(), new appAttributes());
			} catch (Exception)
			{
				// discard
			} finally
			{
				_isInitialized = _service.appConfig.config.HasValues;

				if (!_isInitialized)
				{
					Debug.LogWarning("Remote config is empty. Built-in defaults will be used.");
				}
			}
		}

		private void HandleFetchCompleted (ConfigResponse configResponse)
		{
			_service.FetchCompleted -= HandleFetchCompleted;

			#if UNITY_EDITOR || DEVELOPMENT_BUILD
			JObject body = configResponse.body;
			string  json = body.ToString(Application.isEditor ? Formatting.Indented : Formatting.None);
			Debug.Log(json);
			#endif

			switch (configResponse.requestOrigin)
			{
				case ConfigOrigin.Default:
					Debug.Log("No settings loaded this session and no local cache file exists; using default values.");
					break;
				case ConfigOrigin.Cached:
					Debug.Log("No settings loaded this session; using cached values from a previous session.");
					break;
				case ConfigOrigin.Remote:
					Debug.Log("New settings loaded this session; update values accordingly.");
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		public bool HasKey (string key)
		{
			return _service.appConfig.HasKey(key);
		}

		public string[] GetKeys ()
		{
			return _service.appConfig.GetKeys();
		}

		public void ClearCache ()
		{
			Utils.ClearRemoteConfigCache();
		}

		public string GetJson (string key, string defaultValue = "{}")
		{
			return GetInternal(key, _service.appConfig.GetJson, defaultValue);
		}

		public string GetString (string key, string defaultValue = "")
		{
			return GetInternal(key, _service.appConfig.GetString, defaultValue);
		}

		public bool GetBool (string key, bool defaultValue = false)
		{
			return GetInternal(key, _service.appConfig.GetBool, defaultValue);
		}

		public int GetInt (string key, int defaultValue = 0)
		{
			return GetInternal(key, _service.appConfig.GetInt, defaultValue);
		}

		public long GetLong (string key, long defaultValue = 0L)
		{
			return GetInternal(key, _service.appConfig.GetLong, defaultValue);
		}

		public float GetFloat (string key, float defaultValue = 0.0f)
		{
			return GetInternal(key, _service.appConfig.GetFloat, defaultValue);
		}

		private T GetInternal<T> (string key, Func<string, T, T> getter, T defaultValue)
		{
			if (_isInitialized == false)
			{
				Debug.LogWarning("Remote config is not initialized.");
			}

			if (string.IsNullOrEmpty(key))
			{
				Debug.LogError("Remote key is null or empty");
				return defaultValue;
			}

			if (!_service.appConfig.HasKey(key))
			{
				Debug.LogWarning($"Key '{key}' not found in remote config");
				return defaultValue;
			}

			return getter(key, defaultValue);
		}
	}
}
