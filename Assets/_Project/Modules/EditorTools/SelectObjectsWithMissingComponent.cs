using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace Modules.EditorTools
{
	public static class SelectObjectsWithMissingComponent
	{
		[MenuItem("Tools/Select objects with missing components")]
		public static void Do ()
		{
			Selection.objects = GetRootObjects()
			                    .SelectMany(static gameObject => gameObject.GetComponentsInChildren<Transform>())
			                    .Select(static transform => transform.gameObject)
			                    .Where(static gameObject => gameObject.GetComponents<Component>().Any(static component => component == null))
			                    .Select(static gameObject => (Object)gameObject)
			                    .ToArray();
		}

		private static IEnumerable<GameObject> GetRootObjects ()
		{
			PrefabStage      prefabStage = PrefabStageUtility.GetCurrentPrefabStage();
			List<GameObject> rootObjects = new List<GameObject>();

			if (prefabStage != null)
			{
				rootObjects.Add(prefabStage.prefabContentsRoot);
			} else
			{
				int sceneCount = SceneManager.sceneCount;

				for (int i = 0; i < sceneCount; i++)
				{
					List<GameObject> sceneRootObjects = new List<GameObject>();

					Scene scene = SceneManager.GetSceneAt(i);
					scene.GetRootGameObjects(sceneRootObjects);

					rootObjects.AddRange(sceneRootObjects);
				}
			}

			return rootObjects;
		}
	}
}
