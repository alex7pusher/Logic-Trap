using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;


namespace Modules.Ads.Abstractions
{
	[PublicAPI]
	public interface IInterstitialAd
	{
		public bool IsReady {get;}

		DateTime? LastSuccessfulShowTime {get;}

		event Action<AdRevenueInfo> RevenuePaid;

		void Initialize ();

		public UniTask ShowAsync (string placement, CancellationToken cancellationToken = default);
	}
}
