using UnityEngine;


namespace Modules.AudioService
{
	internal delegate void PlaybackRequested (
		AudioClip clip,
		AudioClipType clipType,
		float volume
	);
}
