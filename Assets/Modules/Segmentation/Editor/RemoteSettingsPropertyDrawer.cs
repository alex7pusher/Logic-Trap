using UnityEditor;
using UnityEngine;


namespace Modules.Segmentation.Core.Editor
{
	[CustomPropertyDrawer(typeof(IRemoteSettingsWrapper), true)]
	internal class RemoteSettingsPropertyDrawer : PropertyDrawer
	{
		private const float Padding     = 6.0f;
		private const float ButtonWidth = 40.0f;

		public override float GetPropertyHeight (SerializedProperty property, GUIContent label)
		{
			SerializedProperty settingsProperty = property.FindPropertyRelative("_settings");

			return EditorGUI.GetPropertyHeight(settingsProperty, label, true) + Padding * 2;
		}

		public override void OnGUI (Rect position, SerializedProperty property, GUIContent label)
		{
			EditorGUI.BeginProperty(position, label, property);

			EditorGUI.HelpBox(position, null, MessageType.None);

			position.xMin += Padding;
			position.xMax -= Padding;
			position.yMin += Padding;
			position.yMax -= Padding;

			SerializedProperty settingsProperty = property.FindPropertyRelative("_settings");

			DrawCopyButton(position, settingsProperty);
			DrawPasteButton(position, settingsProperty);

			label.text = ObjectNames.NicifyVariableName(settingsProperty.type);

			EditorGUI.PropertyField(position, settingsProperty, label, true);

			EditorGUI.EndProperty();

			property.serializedObject.ApplyModifiedProperties();
		}

		private static void DrawCopyButton (Rect position, SerializedProperty property)
		{
			Rect buttonRect = new Rect(
				position.xMax - ButtonWidth * 2,
				position.yMin,
				ButtonWidth,
				EditorGUIUtility.singleLineHeight
			);

			GUIContent content = new GUIContent("Copy") { tooltip = "Copy to Clipboard" };

			if (GUI.Button(buttonRect, content, EditorStyles.miniButtonLeft))
			{
				property.CopyToClipboard();
			}
		}

		private static void DrawPasteButton (Rect position, SerializedProperty property)
		{
			Rect buttonRect = new Rect(
				position.xMax - ButtonWidth,
				position.yMin,
				ButtonWidth,
				EditorGUIUtility.singleLineHeight
			);

			GUIContent content = new GUIContent("Paste") { tooltip = "Paste from Clipboard" };

			if (GUI.Button(buttonRect, content, EditorStyles.miniButtonRight))
			{
				property.PasteFromClipboard();
			}
		}
	}
}
