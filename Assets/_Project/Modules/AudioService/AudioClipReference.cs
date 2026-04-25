using System;
using JetBrains.Annotations;
using UnityEngine;


namespace Modules.AudioService
{
	[PublicAPI]
	[Serializable]
	public sealed class AudioClipReference
	{
		[SerializeField] private AudioClipPack _audioClipPack;
		[SerializeField] private string        _id;
		[SerializeField] private float         _volume = 1f;

		internal string Id     => _id;
		internal float  Volume => _volume;

		internal static event PlaybackRequested PlaybackRequested;

		private void PlayAs (AudioClipType audioClipType, float? volume)
		{
			PlaybackRequested?.Invoke(
				_audioClipPack.GetAudioClip(_id),
				audioClipType,
				Mathf.Clamp01(volume ?? _volume)
			);
		}

		public void PlayAsUI (float? volume = null)
		{
			PlayAs(AudioClipType.Ui, volume);
		}

		public void PlayAsSfx (float? volume = null, float pitch = 1)
		{
			PlayAs(AudioClipType.Sfx, volume);
		}
	}
}
