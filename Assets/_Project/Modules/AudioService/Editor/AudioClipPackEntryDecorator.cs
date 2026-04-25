using System;
using System.Reflection;


namespace Modules.AudioService.Editor
{
	internal sealed class AudioClipPackEntryDecorator
	{
		private AudioClipPackEntry _entry;

		private AudioClipPackEntryDecorator () {}

		public static AudioClipPackEntryDecorator From (AudioClipPackEntry entry)
		{
			return new AudioClipPackEntryDecorator { _entry = entry };
		}

		internal void RegenerateID ()
		{
			const string propertyName = "_id";

			PropertyInfo propertyInfo = _entry.GetType().GetProperty(propertyName);

			if (propertyInfo != null)
				propertyInfo.SetValue(_entry, Guid.NewGuid().ToString());

			throw new Exception($"Property '{propertyName}' not found in AudioClipPackEntry.");
		}
	}
}
