using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;


namespace Modules.AudioService.Editor
{
	[CustomPropertyDrawer(typeof(AudioClipReference))]
	internal sealed class AudioClipReferencePropertyDrawer : PropertyDrawer
	{
		private readonly GUIStyle _volumeLabelStyle = new(EditorStyles.label) { alignment = TextAnchor.MiddleRight };

		public override float GetPropertyHeight (SerializedProperty property, GUIContent label)
		{
			return EditorGUIUtility.singleLineHeight * 3 + EditorGUIUtility.standardVerticalSpacing * 2 + 4;
		}

		// ReSharper disable once CognitiveComplexity
		public override void OnGUI (Rect position, SerializedProperty audioClipReferenceProperty, GUIContent label)
		{
			SerializedObject serializedObject = audioClipReferenceProperty.serializedObject;
			Object           targetObject     = serializedObject.targetObject;

			EditorGUI.BeginProperty(position, label, audioClipReferenceProperty);

			SerializedProperty audioClipPackProperty = audioClipReferenceProperty.FindPropertyRelative("_audioClipPack");

			EditorGUI.HelpBox(
				new Rect(position.x, position.y, position.width,
					position.height - EditorGUIUtility.standardVerticalSpacing),
				string.Empty,
				MessageType.None
			);

			EditorGUI.LabelField(
				new Rect(position.x + 4, position.y, position.width / 2 - EditorGUIUtility.standardVerticalSpacing / 2,
					EditorGUIUtility.singleLineHeight),
				label
			);

			SerializedProperty entriesProperty = null;

			if (audioClipPackProperty.objectReferenceValue == null)
			{
				EditorGUI.PropertyField(
					new Rect(
						position.x + 4,
						position.y + EditorGUIUtility.singleLineHeight,
						position.width - 8,
						EditorGUIUtility.singleLineHeight),
					audioClipPackProperty,
					GUIContent.none
				);
			} else
			{
				EditorGUI.PropertyField(
					new Rect(
						position.x + 4,
						position.y + EditorGUIUtility.singleLineHeight,
						position.width / 2 - EditorGUIUtility.standardVerticalSpacing / 2 - 8,
						EditorGUIUtility.singleLineHeight),
					audioClipPackProperty,
					GUIContent.none
				);

				AudioClipPack audioClipPack = (AudioClipPack)audioClipPackProperty.objectReferenceValue;

				if (audioClipPack != null)
				{
					SerializedObject serializedAudioClipPack = new SerializedObject(audioClipPack);
					entriesProperty = serializedAudioClipPack.FindProperty("_entries");
				}
			}

			if (entriesProperty == null || entriesProperty.arraySize == 0)
			{
				if (audioClipPackProperty.objectReferenceValue != null)
					EditorGUI.LabelField(
						new Rect(
							position.width / 2 + EditorGUIUtility.standardVerticalSpacing / 2 + 16,
							position.y + EditorGUIUtility.singleLineHeight,
							position.width / 2 - EditorGUIUtility.standardVerticalSpacing / 2 - 8,
							EditorGUIUtility.singleLineHeight),
						"Pack is empty."
					);
			} else
			{
				string[] audioClipNames = new string[entriesProperty.arraySize];
				string[] audioClipIds   = new string[entriesProperty.arraySize];

				for (int i = 0; i < audioClipNames.Length; i++)
				{
					SerializedProperty audioClipPackEntryProperty = entriesProperty.GetArrayElementAtIndex(i);
					audioClipNames[i] = audioClipPackEntryProperty.FindPropertyRelative("_name").stringValue;
					audioClipIds[i]   = audioClipPackEntryProperty.FindPropertyRelative("_id").stringValue;
				}

				SerializedProperty audioClipReferenceId     = audioClipReferenceProperty.FindPropertyRelative("_id");
				SerializedProperty audioClipReferenceVolume = audioClipReferenceProperty.FindPropertyRelative("_volume");

				int currentAudioClipIdIndex =
					Mathf.Max(0, Array.IndexOf(audioClipIds, audioClipReferenceId.stringValue));

				string id = audioClipIds[EditorGUI.Popup(
					new Rect(
						position.width / 2 + 4,
						position.y + EditorGUIUtility.singleLineHeight,
						position.width / 2 - 7,
						EditorGUIUtility.singleLineHeight
					),
					currentAudioClipIdIndex,
					audioClipNames
				)];

				audioClipReferenceId.stringValue = id;

				EditorGUI.LabelField(
					new Rect(
						position.x + 4,
						position.y + EditorGUIUtility.singleLineHeight * 2 + EditorGUIUtility.standardVerticalSpacing,
						position.width / 2 - EditorGUIUtility.standardVerticalSpacing / 2 - 8,
						EditorGUIUtility.singleLineHeight),
					"Volume",
					_volumeLabelStyle
				);

				EditorGUI.Slider(
					new Rect(
						position.width / 2 + 4,
						position.y + EditorGUIUtility.singleLineHeight * 2 + EditorGUIUtility.standardVerticalSpacing,
						position.width / 2 - 8,
						EditorGUIUtility.singleLineHeight
					),
					audioClipReferenceVolume,
					0,
					1,
					GUIContent.none
				);
			}

			EditorGUI.EndProperty();

			if (serializedObject.ApplyModifiedProperties())
				EditorUtility.SetDirty(targetObject);
		}
	}
}
