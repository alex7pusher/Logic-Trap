using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;


namespace Modules.Network
{
	[PublicAPI]
	public sealed class NetworkAwaiter
	{
		private readonly int[] _intervals;

		public bool HasConnection => Application.internetReachability != NetworkReachability.NotReachable;

		public NetworkAwaiter (int[] intervals)
		{
			if (intervals == null || intervals.Length == 0)
				throw new ArgumentException("At least one interval must be provided.", nameof(intervals));

			if (intervals.Any(static interval => interval <= 0))
				throw new ArgumentException("All intervals must be greater than zero.", nameof(intervals));

			_intervals = intervals;
		}

		/// <summary>
		/// Waits until an internet connection is established or intervals are exhausted. If 'reuseLastIntervalUntilConnected' is true, the last interval will be used indefinitely.
		/// </summary>
		/// <param name="cancellationToken">Token to cancel the waiting operation.</param>
		/// <param name="reuseLastIntervalUntilConnected">Indicates if the last interval should be used indefinitely until a connection is established.</param>
		/// <param name="callerName">Caller name for debugging purposes.</param>
		/// <returns>Returns true if the connection is established; otherwise false.</returns>
		public async UniTask<bool> WaitForConnection (
			bool reuseLastIntervalUntilConnected = false,
			CancellationToken cancellationToken = default,
			[CallerMemberName] string callerName = ""
		)
		{
			Queue<int> intervalsQueue = new(_intervals);

			while (!HasConnection && intervalsQueue.Count > 0)
			{
				if (cancellationToken.IsCancellationRequested)
				{
					break;
				}

				int interval = GetInterval(intervalsQueue, reuseLastIntervalUntilConnected);

				Debug.Log($"{callerName}: Checking connection in {interval.ToString(CultureInfo.InvariantCulture)} seconds...");

				await UniTask.Delay(TimeSpan.FromSeconds(interval), cancellationToken: cancellationToken);

				if (HasConnection)
				{
					Debug.Log($"{callerName}: Internet connection established.");
					break;
				}
			}

			return HasConnection;
		}

		private static int GetInterval (Queue<int> intervals, bool useLastIntervalUntilConnected)
		{
			int interval = intervals.Dequeue();

			if (intervals.Count == 0 && useLastIntervalUntilConnected)
			{
				intervals.Enqueue(interval);
			}

			return interval;
		}
	}
}
