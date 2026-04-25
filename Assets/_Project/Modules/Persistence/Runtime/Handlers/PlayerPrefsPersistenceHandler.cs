using System;
using JetBrains.Annotations;
using Modules.Persistence.Utilities;
using UnityEngine;


namespace Modules.Persistence.Handlers
{
	[PublicAPI]
	public class PlayerPrefsPersistenceHandler
	{
		private readonly string _key;

		private PlayerPrefsPersistenceHandler (string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentException("The key cannot be null or empty.", nameof(key));
			}

			_key = key;
		}

		public static bool TryLoad (string key, out string data, bool decompress = false)
		{
			return new PlayerPrefsPersistenceHandler(key).TryLoad(out data, decompress);
		}

		public static void Save (string key, string data, bool compress = false)
		{
			new PlayerPrefsPersistenceHandler(key).Save(data, compress);
		}

		public static void Clear (string key)
		{
			new PlayerPrefsPersistenceHandler(key).Clear();
		}

		private bool TryLoad (out string data, bool decompress)
		{
			data = null;

			if (PlayerPrefs.HasKey(_key) == false)
			{
				return false;
			}

			data = PlayerPrefs.GetString(_key);

			if (data.Equals(string.Empty) == false)
			{
				return decompress == false || CompressionHelper.TryDecompress(data, out data);
			}

			Debug.LogError($"PlayerPrefs value for key {_key} is empty.");
			return false;
		}

		private void Save (string data, bool compress)
		{
			if (string.IsNullOrEmpty(data))
			{
				throw new ArgumentException("The data cannot be null or empty.", nameof(data));
			}

			if (compress)
			{
				data = CompressionHelper.Compress(data);
			}

			PlayerPrefs.SetString(_key, data);
		}

		private void Clear ()
		{
			PlayerPrefs.DeleteKey(_key);
		}
	}
}
