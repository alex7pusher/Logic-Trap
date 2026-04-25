using System;
using Modules.AudioService;
using Modules.Persistence.Handlers;
using Newtonsoft.Json;
using UnityEngine;
using Zenject;

namespace SeekAndSort.Runtime.Preferences
{
	[Serializable]
	public sealed class PreferencesService : IInitializable
	{
		private const string Key = "preferences";

		[JsonProperty("sound_enabled")] private bool _isSoundEnabled = true;

		private readonly IAudioService _audioService;

		public bool IsSoundEnabled => _isSoundEnabled;

		public PreferencesService (IAudioService audioService)
		{
			_audioService = audioService;
		}

		public void Initialize ()
		{
			TryLoad();
			ApplyState();
		}

		public bool TryLoad ()
		{
			if (!PlayerPrefsPersistenceHandler.TryLoad(Key, out string data, decompress: false))
			{
				return false;
			}

			try
			{
				JsonConvert.PopulateObject(data, this);
				return true;
			} catch (Exception e)
			{
				Debug.LogException(new Exception($"Failed to load preferences: {e.Message}"));
				return false;
			}
		}

		public void Reset ()
		{
			_isSoundEnabled = true;

			Save();
			ApplyState();
		}

		private void Save ()
		{
			string json = JsonConvert.SerializeObject(this, Formatting.Indented);

			PlayerPrefsPersistenceHandler.Save(Key, json, compress: false);
		}

		private void ApplyState ()
		{
			ApplySoundEnabled();
		}

		public void SetSoundEnabled (bool value)
		{
			_isSoundEnabled = value;

			ApplySoundEnabled();
			Save();
		}

		private void ApplySoundEnabled ()
		{
			if (_isSoundEnabled)
			{
				_audioService.UnmuteAudio();
			} else
			{
				_audioService.MuteAudio();
			}
		}
	}
}
