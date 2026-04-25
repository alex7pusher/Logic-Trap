using JetBrains.Annotations;
using UnityEngine;
using Zenject;


namespace Modules.UISystem.Zenject.Factories
{
	[UsedImplicitly]
	internal class DialogFactory : IFactory<UIDialog, Transform, UIDialog>
	{
		private readonly DiContainer _container;

		public DialogFactory (DiContainer container)
		{
			_container = container;
		}

		public UIDialog Create (UIDialog prototype, Transform parent)
		{
			UIDialog dialog = _container.InstantiatePrefabForComponent<UIDialog>(prototype, parent);

			dialog.gameObject.name = prototype.name;

			return dialog;
		}

		[UsedImplicitly]
		internal class Contract : PlaceholderFactory<UIDialog, Transform, UIDialog> {}
	}
}
