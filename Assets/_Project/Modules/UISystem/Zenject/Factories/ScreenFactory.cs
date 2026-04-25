using JetBrains.Annotations;
using UnityEngine;
using Zenject;


namespace Modules.UISystem.Zenject.Factories
{
	[UsedImplicitly]
	internal class ScreenFactory : IFactory<UIScreen, Transform, UIScreen>
	{
		private readonly DiContainer _container;

		public ScreenFactory (DiContainer container)
		{
			_container = container;
		}

		public UIScreen Create (UIScreen prototype, Transform parent)
		{
			UIScreen screen = _container.InstantiatePrefabForComponent<UIScreen>(prototype, parent);

			screen.gameObject.name = prototype.name;

			return screen;
		}

		[UsedImplicitly]
		internal class Contract : PlaceholderFactory<UIScreen, Transform, UIScreen> {}
	}
}
