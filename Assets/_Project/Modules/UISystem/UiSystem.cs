using System;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;
using Object = UnityEngine.Object;


namespace Modules.UISystem
{
	[UsedImplicitly]
	internal class UISystem : IUISystem
	{
		private readonly PrototypeProvider _prototypeProvider;

		private readonly Func<UIScreen, Transform, UIScreen> _screenFactory;
		private readonly Func<UIDialog, Transform, UIDialog> _dialogFactory;

		private readonly UIRoot _root;

		public Camera Camera => _root.Camera;
		public Canvas Canvas => _root.Canvas;

		public UISystem (
			int cacheSize,
			UIRoot root,
			Func<UIScreen, Transform, UIScreen> screenFactory = null,
			Func<UIDialog, Transform, UIDialog> dialogFactory = null
		)
		{
			_root              = root;
			_screenFactory     = screenFactory ?? BuiltInScreenFactory;
			_dialogFactory     = dialogFactory ?? BuiltInDialogFactory;
			_prototypeProvider = new PrototypeProvider(cacheSize);
		}

		public async UniTask<TScreen> SpawnScreen<TScreen> () where TScreen : UIScreen
		{
			UIScreen prototype = await _prototypeProvider.GetScreenPrototype<TScreen>();
			UIScreen screen    = _screenFactory(prototype, _root.Canvas.transform);

			screen.gameObject.name = prototype.name;

			screen.FadeIn();

			return (TScreen)screen;
		}

		public async UniTask<TDialog> SpawnDialog<TDialog> () where TDialog : UIDialog
		{
			UIDialog prototype = await _prototypeProvider.GetDialogPrototype<TDialog>();
			UIDialog dialog    = _dialogFactory(prototype, _root.Canvas.transform);

			dialog.gameObject.name = prototype.name;

			dialog.FadeIn();

			return (TDialog)dialog;
		}

		public UniTask FadeInAsync (float duration = 1)
		{
			return _root.Fade.FadeIn(duration);
		}

		public UniTask FadeOutAsync (float duration = 1)
		{
			return _root.Fade.FadeOut(duration);
		}

		private static UIScreen BuiltInScreenFactory (UIScreen prototype, Transform parent)
		{
			UIScreen screen = Object.Instantiate(prototype, parent);

			screen.gameObject.name = prototype.name;

			return screen;
		}

		private static UIDialog BuiltInDialogFactory (UIDialog prototype, Transform parent)
		{
			UIDialog dialog = Object.Instantiate(prototype, parent);

			dialog.gameObject.name = prototype.name;

			return dialog;
		}
	}
}
