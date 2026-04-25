using System;
using UnityEngine;


namespace Modules.AudioService
{
	[Serializable]
	internal sealed class AudioClipPackEntry
	{
		[SerializeField] private string _name;

		[SerializeField] private AudioClip _audioClip;

		[SerializeField] [HideInInspector] private string _id;

		public string    Name => _name;
		public AudioClip Clip => _audioClip;
		public string    Id   => _id;
	}
}
