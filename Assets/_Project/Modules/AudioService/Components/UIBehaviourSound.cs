using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;


namespace Modules.AudioService.Components
{
	public abstract class UIBehaviourSound<TComponent> : MonoBehaviour where TComponent : UIBehaviour
	{
		[SerializeField] private AudioClipReference _sfx;

		protected TComponent Component;

		private void Awake ()
		{
			Component = GetComponent<TComponent>();
		}

		private void Start ()
		{
			if (string.IsNullOrEmpty(_sfx.Id))
			{
				#if UNITY_EDITOR
				Transform root    = transform.root;
				string    message = $"<color=#00FFFF>{root.name}/{AnimationUtility.CalculateTransformPath(transform, root)}</color>: sfx is not assigned.";
				#else
				string message = $"{gameObject.name}: sfx is not assigned.";
				#endif

				Debug.LogWarning(message, gameObject);

				Destroy(this);
			}

			AddListener();
		}

		protected abstract void AddListener ();

		protected void PlaySfx ()
		{
			_sfx.PlayAsUI();
		}
	}
}
