using Newtonsoft.Json;


namespace Modules.Segmentation.Core.Extensions
{
	internal static class ObjectExtensions
	{
		internal static object DeepCopy (this object self)
		{
			string json = JsonConvert.SerializeObject(self);
			return JsonConvert.DeserializeObject(json, self.GetType());
		}
	}
}
