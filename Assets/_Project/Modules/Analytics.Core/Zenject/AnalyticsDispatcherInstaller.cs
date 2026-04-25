using UnityEngine;
using Zenject;


namespace Modules.Analytics.Core.Zenject
{
	[CreateAssetMenu(fileName = "Analytics Dispatcher Installer", menuName = "Modules/Analytics/Dispatcher Installer")]
	public sealed class AnalyticsDispatcherInstaller : ScriptableObjectInstaller
	{
		[SerializeField] private DispatcherSettings _settings;

		public override void InstallBindings ()
		{
			Container.Bind<AnalyticsDispatcher>()
			         .AsSingle()
			         .WithArguments(_settings);
		}
	}
}
