using System;
using UnityEngine;


namespace Modules.Ads.Applovin
{
	[Serializable]
	internal class AdSettings
	{
		[SerializeField] private string _androidUnitId;
		[SerializeField] private string _iosUnitId;

		internal string UnitId => Application.platform == RuntimePlatform.IPhonePlayer
			? _iosUnitId
			: _androidUnitId;
	}
}
