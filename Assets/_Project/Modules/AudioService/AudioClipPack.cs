using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace Modules.AudioService
{
	[CreateAssetMenu(menuName = "Systems/Audio/Audio Clip Pack")]
	[Serializable]
	internal sealed class AudioClipPack : ScriptableObject
	{
		[SerializeField] private AudioClipPackEntry[] _entries;

		public IReadOnlyList<AudioClipPackEntry> Entries => _entries;

		private Lazy<Dictionary<string, AudioClipPackEntry>> _lookup;

		private void OnEnable ()
		{
			CheckForDuplicateNames();
			CheckForEmptyNames();

			_lookup = new Lazy<Dictionary<string, AudioClipPackEntry>>(LookupFactory);
		}

		public AudioClip GetAudioClip (string id)
		{
			if (_lookup.Value.TryGetValue(id, out AudioClipPackEntry entry) == false)
				throw new Exception($"AudioClipPack '{name}' does not contain an entry with id '{id}'.");

			return entry.Clip;
		}

		private void CheckForDuplicateNames ()
		{
			string[] duplicateNames = _entries.GroupBy(static entry => entry.Name)
			                                  .Where(static group => group.Count() > 1)
			                                  .Select(static duplicate => duplicate.Key).ToArray();

			if (duplicateNames.Any())
				throw new Exception(
					$"{nameof(AudioClipPack)} \"{name}\" contains duplicate names.\nNames:\n{string.Join(",\n", duplicateNames)}");
		}

		private void CheckForEmptyNames ()
		{
			if (_entries.Any(static entry => string.IsNullOrEmpty(entry.Name)))
				throw new Exception($"{nameof(AudioClipPack)} '{name}' contains entries with empty names.");
		}

		internal Dictionary<string, AudioClipPackEntry> LookupFactory ()
		{
			return _entries.ToDictionary(static entry => entry.Id);
		}
	}
}
