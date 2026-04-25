using System;
using JetBrains.Annotations;
using UnityEngine;


namespace Modules.Segmentation.Core
{
	[PublicAPI]
	[Serializable]
	public abstract class RemoteSettingsWrapper<TSettings> : IRemoteSettingsWrapper where TSettings : class
	{
		public abstract string RemoteKey {get;}

		[SerializeField] private TSettings _settings;

		public object Settings => _settings;
	}
}
