using SeekAndSort.Runtime.Gameplay.UI;
using UnityEngine;
using UnityEngine.UI;

namespace SeekAndSort.Runtime.Gameplay.Management
{
	public class GameplayRoot : MonoBehaviour
	{
		[SerializeField] private GameplayUI _gameplayUI;
		[SerializeField] private Transform  _levelRoot;
		[SerializeField] private Image  _levelBackground;
		[SerializeField] private Canvas  _canvas;
		[SerializeField] private Camera  _camera;

		public GameplayUI GameplayUI => _gameplayUI;
		public Transform  LevelRoot  => _levelRoot;
		public Canvas  Canvas  => _canvas;
		public Camera  Camera  => _camera;

		public void SetBgColor(Color color)
		{
			_camera.backgroundColor = color;
			//_levelBackground.color = color;
		}
	}
}