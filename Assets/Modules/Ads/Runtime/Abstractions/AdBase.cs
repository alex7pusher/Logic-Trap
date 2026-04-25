using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Network;
using UnityEngine;


namespace Modules.Ads.Abstractions
{
	[PublicAPI]
	public abstract class AdBase : IDisposable
	{
		private readonly NetworkAwaiter _networkAwaiter = new(intervals: new[] { 3, 10, 20 });

		private int _loadAttempts;

		public abstract void Initialize ();

		protected async UniTask LoadAsync ()
		{
			using (CancellationTokenSource tokenSource = new())
			{
				try
				{
					await _networkAwaiter.WaitForConnection(reuseLastIntervalUntilConnected: true, tokenSource.Token);

					LoadInternal();

					_loadAttempts = 0;
				} catch (OperationCanceledException)
				{
					Debug.LogWarning("Failed to load ad: no internet connection");
				}
			}
		}

		public void Load ()
		{
			LoadAsync().Forget();
		}

		protected async UniTask RetryLoadAsync ()
		{
			double delay = Mathf.Pow(2, Math.Min(6, ++_loadAttempts));
			await UniTask.Delay(TimeSpan.FromSeconds(delay));
			await LoadAsync();
		}

		protected void RetryLoad ()
		{
			RetryLoadAsync().Forget();
		}

		protected abstract void LoadInternal ();

		public abstract void Dispose ();
	}
}
