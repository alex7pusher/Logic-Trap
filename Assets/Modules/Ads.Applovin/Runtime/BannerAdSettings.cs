// ReSharper disable UnusedMember.Local

using System;
using UnityEngine;


namespace Modules.Ads.Applovin
{
	[Serializable]
	internal class BannerAdSettings : AdSettings
	{
		[SerializeField] private MaxSdkBase.BannerPosition _position;

		internal MaxSdkBase.BannerPosition Position => _position;
	}
}
