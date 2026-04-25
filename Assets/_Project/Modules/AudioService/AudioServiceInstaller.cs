using UnityEngine;
using UnityEngine.Audio;
using Zenject;


namespace Modules.AudioService
{
	[CreateAssetMenu(fileName = "Audio Service Installer", menuName = "Systems/Audio/Installer")]
	internal sealed class AudioServiceInstaller : ScriptableObjectInstaller
	{
		[Space]
		[SerializeField] private AudioMixer _mixer;
		[SerializeField] private bool _installAudioListener    = true;
		[SerializeField] private bool _preventStackedPlaybacks = true;

		public override void InstallBindings ()
		{
			BindMixer();
			BindAudioListener();
			BindAudioService();
		}

		private void BindMixer ()
		{
			Container.BindInstance(_mixer)
			         .AsSingle();
		}

		private void BindAudioService ()
		{
			Container.BindInterfacesTo<AudioService>()
			         .FromNewComponentOnNewGameObject()
			         .WithGameObjectName("Audio Service")
			         .AsSingle()
			         .OnInstantiated(OnAudioServiceInstantiated)
			         .NonLazy();
		}

		private void OnAudioServiceInstantiated (InjectContext injectContext, object instance)
		{
			AudioService audioService = (AudioService)instance;

			audioService.SetPreventStackedPlaybacks(_preventStackedPlaybacks);
		}

		private void BindAudioListener ()
		{
			if (_installAudioListener == false)
				return;

			Container.Bind<AudioListener>()
			         .FromNewComponentOnNewGameObject()
			         .WithGameObjectName("Audio Listener")
			         .AsSingle()
			         .NonLazy();
		}
	}
}
