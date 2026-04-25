using System;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace Modules.AudioService
{
	internal sealed class AudioGroupInfo : IDisposable
	{
		internal AudioSource AudioSource {get;}

		internal AudioGroupInfo (AudioSource audioSource, bool stopOnSceneChange)
		{
			AudioSource = audioSource;

			if (stopOnSceneChange)
				SceneManager.activeSceneChanged += StopOnSceneChange;
		}

		private void StopOnSceneChange (Scene _, Scene __) => AudioSource.Stop();

		public void Dispose ()
		{
			SceneManager.activeSceneChanged -= StopOnSceneChange;
		}
	}
}
