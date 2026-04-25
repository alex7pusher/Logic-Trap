using UnityEngine;


namespace Modules.UISystem.SafeArea
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform))]
	internal class SafeAreaPadding : MonoBehaviour
	{
		[SerializeField] private ScreenEdgeFlags _edges = ScreenEdgeFlags.None;

		private RectTransform _rectTransform;
		private float         _canvasScaleFactor;

		private void Awake ()
		{
			_rectTransform     = GetComponent<RectTransform>();
			_canvasScaleFactor = GetComponentInParent<Canvas>().scaleFactor;
		}

		private void Start ()
		{
			SetMargins();
		}

		private void SetMargins ()
		{
			Vector2 offsetMin = _rectTransform.offsetMin;
			Vector2 offsetMax = _rectTransform.offsetMax;

			if (_edges.HasFlag(ScreenEdgeFlags.Top))
				_rectTransform.offsetMax = new Vector2(offsetMax.x, -SafeAreaUtilities.TopMargin / _canvasScaleFactor);

			if (_edges.HasFlag(ScreenEdgeFlags.Bottom))
				_rectTransform.offsetMin = new Vector2(offsetMin.x, SafeAreaUtilities.BottomMargin / _canvasScaleFactor);

			if (_edges.HasFlag(ScreenEdgeFlags.Left))
				_rectTransform.offsetMin = new Vector2(SafeAreaUtilities.LeftMargin / _canvasScaleFactor, offsetMin.y);

			if (_edges.HasFlag(ScreenEdgeFlags.Right))
				_rectTransform.offsetMax = new Vector2(-SafeAreaUtilities.RightMargin / _canvasScaleFactor, offsetMax.y);
		}
	}
}
