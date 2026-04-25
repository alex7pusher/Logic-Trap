using System;
using UnityEngine;


namespace Modules.Ads.Applovin
{
	// TODO Refactor: rename
	[Serializable]
	internal class ServiceSettings
	{
		#if UNITY_EDITOR
		[SerializeField] private bool _suspendAdsInEditor;

		internal bool SuspendAdsInEditor => _suspendAdsInEditor;
		#endif
	}
}
