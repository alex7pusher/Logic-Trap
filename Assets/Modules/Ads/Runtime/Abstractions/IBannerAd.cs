using System;
using JetBrains.Annotations;
using UnityEngine;


namespace Modules.Ads.Abstractions
{
	[PublicAPI]
	public interface IBannerAd
	{
		public event Action<AdRevenueInfo> RevenuePaid;

		void Initialize ();

		void Show ();

		void        Hide ();
		Rect GetRect();
	}
}
