using System.Collections;
using UnityEngine;
using Zenject;


namespace Modules.AppCore.Zenject
{
	internal class EntryPoint : MonoBehaviour
	{
		private SceneContext _sceneContext;

		private IEnumerator Start ()
		{
			_sceneContext = SceneContext.Create();
			_sceneContext.Run();

			yield return null;

			Cleanup();
		}

		private void Cleanup ()
		{
			Destroy(_sceneContext.gameObject);
			Destroy(gameObject);
		}
	}
}
