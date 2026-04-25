using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Bootstrap.Interfaces;
using Unity.Services.Core;
using UnityEngine;

namespace SeekAndSort.Runtime.Bootstrap.Steps
{
	[UsedImplicitly]
	public class UnityServicesBootstrapStage : IBootstrapStage
	{
		public async UniTask Execute(CancellationToken cancellationToken = default)
		{
			try
			{
				await UnityServices.InitializeAsync();
			} 
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
	}
}