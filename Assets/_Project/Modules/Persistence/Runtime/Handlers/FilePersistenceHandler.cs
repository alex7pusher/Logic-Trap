using System;
using System.IO;
using System.Text.RegularExpressions;
using JetBrains.Annotations;
using Modules.Persistence.Utilities;
using UnityEngine;


namespace Modules.Persistence.Handlers
{
	[PublicAPI]
	public class FilePersistenceHandler
	{
		private string _path;
		private string _backupPath;
		private string _tempPath;

		private FilePersistenceHandler (string path)
		{
			ConstructPaths(path);
		}

		private void ConstructPaths (string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new ArgumentException("File name cannot be null or empty.", nameof(path));
			}

			if (Path.HasExtension(path) == false)
			{
				throw new ArgumentException("File name must have an extension.", nameof(path));
			}

			const string backupFileExtension = ".bak";
			const string tempFileExtension   = ".tmp";

			_path = path;

			_backupPath = Path.ChangeExtension(_path, backupFileExtension);
			_tempPath   = Path.ChangeExtension(_path, tempFileExtension);

			_path       = FixPath(_path);
			_backupPath = FixPath(_backupPath);
			_tempPath   = FixPath(_tempPath);
		}

		public static bool TryLoad (string path, out string data, bool decompress = false)
		{
			return new FilePersistenceHandler(path).TryLoad(out data, decompress);
		}

		public static void Save (string path, string data, bool compress = false)
		{
			new FilePersistenceHandler(path).Save(data, compress);
		}

		public static void Clear (string path)
		{
			new FilePersistenceHandler(path).Clear();
		}

		private bool TryLoad (out string data, bool decompress)
		{
			data = null;
			string filePath = GetFilePathToLoad();

			if (filePath == null)
			{
				return false;
			}

			if (new FileInfo(filePath).Length != 0)
			{
				data = File.ReadAllText(filePath);
				return decompress == false || CompressionHelper.TryDecompress(data, out data);
			}

			Debug.LogWarning($"File '{filePath}' is empty.");
			return false;
		}

		private string GetFilePathToLoad ()
		{
			if (File.Exists(_path))
			{
				return _path;
			}

			return File.Exists(_backupPath)
				? _backupPath
				: null;
		}

		private void Save (string data, bool compress)
		{
			try
			{
				if (compress)
				{
					data = CompressionHelper.Compress(data);
				}

				File.WriteAllText(_tempPath, data);

				if (File.Exists(_path))
				{
					File.Replace(_tempPath, _path, _backupPath, true);
				} else
				{
					File.Move(_tempPath, _path);
				}

				File.Delete(_backupPath);
			} catch (Exception exception)
			{
				Debug.LogError($"Failed to write file '{_path}': {exception.Message}");
			} finally
			{
				if (File.Exists(_tempPath))
				{
					File.Delete(_tempPath);
				}
			}
		}

		private void Clear ()
		{
			File.Delete(_path);
			File.Delete(_backupPath);
			File.Delete(_tempPath);
		}

		private static string FixPath (string path)
		{
			return Regex.Replace(path, @"[/\\]", Path.DirectorySeparatorChar.ToString());
		}
	}
}
