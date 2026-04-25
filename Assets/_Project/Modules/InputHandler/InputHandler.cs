using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;


namespace Modules.InputHandler
{
	[PublicAPI]
	[RequireComponent(typeof(EventSystem))]
	internal sealed class InputHandler : MonoBehaviour, IInputHandler
	{
		public bool        Enabled            => EventSystem.enabled;
		public GameObject  SelectedGameObject => EventSystem.currentSelectedGameObject;
		public EventSystem EventSystem        {get; private set;}

		public bool IsInputSuspended => EventSystem.enabled == false;

		private readonly List<RaycastResult> _raycastResults = new List<RaycastResult>();

		private void Awake ()
		{
			EventSystem = GetComponent<EventSystem>();
		}

		public bool IsPointerOverGameObject (int pointerId = -1)
		{
			return EventSystem.IsPointerOverGameObject(pointerId);
		}

		public bool IsPointerOverUiElement (int pointerId = -1)
		{
			Touch touch = Input.GetTouch(pointerId);

			PointerEventData pointerEventData = new PointerEventData(EventSystem) {
				position = new Vector2(touch.position.x, touch.position.y)
			};

			_raycastResults.Clear();

			EventSystem.RaycastAll(pointerEventData, _raycastResults);

			return _raycastResults.Count > 0;
		}

		public void SuspendInput ()
		{
			EventSystem.enabled = false;
		}

		public void ResumeInput ()
		{
			EventSystem.enabled = true;
		}

		public void SetSelectedGameObject (GameObject selected)
		{
			EventSystem.SetSelectedGameObject(selected);
		}

		public IDisposable InputSuspended ()
		{
			return new InputSuspendedScope(this);
		}

		private sealed class InputSuspendedScope : IDisposable
		{
			private readonly InputHandler _inputHandler;

			public InputSuspendedScope (InputHandler inputHandler)
			{
				_inputHandler = inputHandler;

				_inputHandler.SuspendInput();
			}

			public void Dispose ()
			{
				_inputHandler.ResumeInput();
			}
		}
	}
}
