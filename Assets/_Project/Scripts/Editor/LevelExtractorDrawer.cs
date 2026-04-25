using UnityEditor;
using UnityEngine;

namespace SeekAndSort.Editor
{
	[CustomEditor(typeof(LevelExtractor))]
	public class LevelExtractorDrawer : UnityEditor.Editor
	{
		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();

			if (GUILayout.Button("Extract Level"))
			{
				
			}
		}
	}
}