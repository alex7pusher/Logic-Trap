using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Audio;
using Zenject;


namespace Modules.AudioService
{
	internal sealed class AudioService : MonoBehaviour, IAudioService, IInitializable, IDisposable
	{
		private AudioMixer _mixer;

		private bool _preventMultiplePlaybacks;

		private readonly Dictionary<AudioClipType, AudioGroupInfo> _audioGroups = new();

		[Inject]
		private void SetDependencies (AudioMixer mixer)
		{
			_mixer = mixer;
		}

		public void Initialize ()
		{
			RegisterMixerGroup(AudioClipType.Ui,    false, false);
			RegisterMixerGroup(AudioClipType.Sfx,   false, true);
			RegisterMixerGroup(AudioClipType.Music, true,  true);

			AudioClipReference.PlaybackRequested += OnPlaybackRequested;
		}

		private AudioSource GetAudioSource (AudioClipType audioClipType)
		{
			if (_audioGroups.TryGetValue(audioClipType, out AudioGroupInfo audioGroupInfo) == false)
				throw new Exception($"Audio group '{audioClipType}' not registered.");

			return audioGroupInfo.AudioSource;
		}

		private readonly HashSet<AudioClip> _playingClipsThisFrame = new();

		private void OnPlaybackRequested (AudioClip clip, AudioClipType clipType, float volume)
		{
			if (_preventMultiplePlaybacks && _playingClipsThisFrame.Add(clip) == false)
				return;

			AudioSource audioSource = GetAudioSource(clipType);

			switch (clipType)
			{
				case AudioClipType.Ui:
				case AudioClipType.Sfx:
					audioSource.PlayOneShot(clip, volume);
					break;
				case AudioClipType.Music:
					audioSource.clip = clip;

					if (audioSource.isPlaying)
						audioSource.Stop();

					audioSource.volume = volume;
					audioSource.Play();

					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		private void RegisterMixerGroup (AudioClipType type, bool loop, bool interruptOnSceneChange)
		{
			string groupName = Enum.GetName(typeof(AudioClipType), type);

			AudioMixerGroup[] matchingGroups = _mixer.FindMatchingGroups(groupName);

			Assert.IsTrue(matchingGroups.Length > 0, $"'{groupName}' mixer group not found.");

			AudioMixerGroup group = matchingGroups[0];

			GameObject groupRoot = new GameObject(groupName);

			groupRoot.transform.SetParent(transform);

			AudioSource audioSource = groupRoot.AddComponent<AudioSource>();

			audioSource.outputAudioMixerGroup = group;
			audioSource.playOnAwake           = false;
			audioSource.loop                  = loop;

			_audioGroups.Add(type, new AudioGroupInfo(
				audioSource,
				interruptOnSceneChange
			));
		}

		public void SetPreventStackedPlaybacks (bool prevent)
		{
			_preventMultiplePlaybacks = prevent;
		}

		private void LateUpdate ()
		{
			_playingClipsThisFrame.Clear();
		}

		public void Dispose ()
		{
			foreach (AudioGroupInfo groupInfo in _audioGroups.Values)
				groupInfo.Dispose();

			AudioClipReference.PlaybackRequested -= OnPlaybackRequested;
		}

		public void MuteAudio ()
		{
			foreach (AudioGroupInfo groupInfo in _audioGroups.Values)
				groupInfo.AudioSource.mute = true;
		}

		public void UnmuteAudio ()
		{
			foreach (AudioGroupInfo groupInfo in _audioGroups.Values)
				groupInfo.AudioSource.mute = false;
		}
	}
}
