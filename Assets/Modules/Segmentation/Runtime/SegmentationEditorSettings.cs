using System;
using JetBrains.Annotations;
using UnityEngine;


namespace Modules.Segmentation.Core
{
	[PublicAPI]
	[Serializable]
	public sealed class SegmentationEditorSettings
	{
		[SerializeField] private bool _forceFallbackSettings;

		public bool ForceFallbackSettings => _forceFallbackSettings;
	}
}
