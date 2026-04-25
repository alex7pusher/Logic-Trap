using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;


namespace Modules.Segmentation.Core
{
	[PublicAPI]
	public interface IRemoteConfig
	{
		UniTask InitializeAsync (CancellationToken cancellationToken = default);

		UniTask FetchAsync (CancellationToken cancellationToken = default);

		void ClearCache ();

		bool HasKey (string key);

		string[] GetKeys ();

		string GetJson (string key, string defaultValue = "{}");

		string GetString (string key, string defaultValue = "");

		bool GetBool (string key, bool defaultValue = false);

		int GetInt (string key, int defaultValue = 0);

		long GetLong (string key, long defaultValue = 0);

		float GetFloat (string key, float defaultValue = 0);
	}
}
