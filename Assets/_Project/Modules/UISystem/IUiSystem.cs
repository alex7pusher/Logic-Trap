using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;


namespace Modules.UISystem
{
	[PublicAPI]
	public interface IUISystem
	{
		public Camera Camera {get;}
		public Canvas Canvas {get;}

		UniTask<TScreen> SpawnScreen<TScreen> () where TScreen : UIScreen;
		UniTask<TDialog> SpawnDialog<TDialog> () where TDialog : UIDialog;

		UniTask FadeInAsync (float duration = 1);
		UniTask FadeOutAsync (float duration = 1);
	}
}
