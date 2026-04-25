using Newtonsoft.Json;
using UnityEngine;


namespace Modules.Segmentation.Unity.Extensions
{
	internal static class ObjectExtensions
	{
		private static readonly JsonSerializerSettings SerializerSettings = new() {
			MissingMemberHandling = MissingMemberHandling.Error
		};


		internal static void ApplyJson (this object target, string json)
		{
			try
			{
				JsonConvert.PopulateObject(json, target, SerializerSettings);
			} catch (JsonSerializationException e)
			{
				Debug.LogException(e);
			}
		}
	}
}
