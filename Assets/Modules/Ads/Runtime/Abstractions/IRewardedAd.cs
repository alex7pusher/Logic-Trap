using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;


namespace Modules.Ads.Abstractions
{
	[PublicAPI]
	public interface IRewardedAd
	{
		public bool IsReady {get;}

		event Action<AdRevenueInfo> RevenuePaid;
		event Action OnLoaded;

		void Initialize ();

		void Load ();

		public UniTask<bool> ShowAsync (string placement, CancellationToken cancellationToken = default);
	}
}
