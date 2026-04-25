using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;


namespace Modules.Segmentation.Core.Editor
{
	internal static class SerializedPropertyExtensions
	{
		internal static void CopyToClipboard (this SerializedProperty property)
		{
			string json = JsonConvert.SerializeObject(property.boxedValue, Formatting.Indented);
			EditorGUIUtility.systemCopyBuffer = json;
			Debug.Log("Copied to Clipboard: " + property.type);
		}

		internal static void PasteFromClipboard (this SerializedProperty property)
		{
			JsonSerializerSettings serializerSettings = new() { MissingMemberHandling = MissingMemberHandling.Error };

			try
			{
				property.boxedValue = JsonConvert.DeserializeObject(
					EditorGUIUtility.systemCopyBuffer,
					property.boxedValue.GetType(),
					serializerSettings
				);

				property.serializedObject.ApplyModifiedProperties();
				EditorUtility.SetDirty(property.serializedObject.targetObject);
			} catch (JsonSerializationException e)
			{
				Debug.LogException(e);
			}
		}
	}
}
