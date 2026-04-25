using SeekAndSort.Runtime.Utilities;
using UnityEngine;
using Zenject;

namespace SeekAndSort.Runtime.Gameplay.Hints
{
	[CreateAssetMenu(fileName = "Hint System Installer", menuName = ProjectUtils.InstallerPath + "Hint System Installer")]
	public class HintSystemInstaller : ScriptableObjectInstaller
	{
		[SerializeField] private HintsConfig _hintsConfig;

		public override void InstallBindings()
		{
			Container.Bind<HintsConfig>()
				.FromInstance(_hintsConfig)
				.AsSingle();

			Container.Bind<HintSystem>()
				.AsSingle()
				.NonLazy();
		}
	}
}