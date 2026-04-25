using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;


namespace Modules.InputHandler
{
	[PublicAPI]
	public interface IInputHandler
	{
		bool        Enabled            {get;}
		GameObject  SelectedGameObject {get;}
		EventSystem EventSystem        {get;}
		bool        IsInputSuspended   {get;}

		bool IsPointerOverGameObject (int pointerId = -1);
		bool IsPointerOverUiElement (int pointerId = -1);
		void SuspendInput ();
		void ResumeInput ();
		void SetSelectedGameObject (GameObject selected);
		IDisposable InputSuspended ();
	}
}
