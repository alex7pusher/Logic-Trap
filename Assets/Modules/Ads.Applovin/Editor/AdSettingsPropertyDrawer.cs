using UnityEditor;
using UnityEngine;


namespace Modules.Ads.Applovin.Editor
{
	[CustomPropertyDrawer(typeof(AdSettings), true)]
	internal class AdSettingsPropertyDrawer : PropertyDrawer
	{
		private const float Padding = 7.0f;

		public override float GetPropertyHeight (SerializedProperty property, GUIContent label)
		{
			return EditorGUI.GetPropertyHeight(property, label, true) + Padding * 2;
		}

		public override void OnGUI (Rect position, SerializedProperty property, GUIContent label)
		{
			EditorGUI.BeginProperty(position, label, property);

			EditorGUI.HelpBox(position, null, MessageType.None);

			position.xMin += Padding;
			position.xMax -= Padding;
			position.yMin += Padding;
			position.yMax -= Padding;

			EditorGUI.PropertyField(position, property, true);

			EditorGUI.EndProperty();
		}
	}
}
