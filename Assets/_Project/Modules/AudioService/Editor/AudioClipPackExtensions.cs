using System.Collections.Generic;
using System.Linq;
using UnityEditor;


namespace Modules.AudioService.Editor
{
	internal static class AudioClipPackExtensions
	{
		[MenuItem("CONTEXT/AudioClipPack/Regenerate IDs", false, 200)]
		private static void RegenerateIDsInspector (MenuCommand menuCommand)
		{
			AudioClipPack audioClipPack = (AudioClipPack)menuCommand.context;

			IReadOnlyList<AudioClipPackEntry> entries = audioClipPack.Entries;

			foreach (AudioClipPackEntryDecorator entry in entries.Select(AudioClipPackEntryDecorator.From))
				entry.RegenerateID();

			EditorUtility.SetDirty(audioClipPack);
			AssetDatabase.SaveAssets();
		}
	}
}
