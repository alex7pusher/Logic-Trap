using System;
using System.IO;
using System.IO.Compression;
using UnityEngine;


namespace Modules.Persistence.Utilities
{
	internal static class CompressionHelper
	{
		public static string Compress (string data)
		{
			byte[] binaryData = System.Text.Encoding.UTF8.GetBytes(data);

			using (MemoryStream compressedStream = new MemoryStream())
			{
				using (GZipStream gZipStream = new GZipStream(compressedStream, CompressionMode.Compress))
				{
					gZipStream.Write(binaryData, 0, binaryData.Length);
				}

				return Convert.ToBase64String(compressedStream.ToArray());
			}
		}

		public static bool TryDecompress (string compressedData, out string decompressedData)
		{
			decompressedData = null;

			byte[] compressedBytes;

			try
			{
				compressedBytes = Convert.FromBase64String(compressedData);
			} catch (Exception e)
			{
				Debug.LogException(e);
				return false;
			}

			using (MemoryStream compressedStream = new MemoryStream(compressedBytes))
			{
				using (GZipStream gZipStream = new GZipStream(compressedStream, CompressionMode.Decompress))
				{
					using (StreamReader reader = new StreamReader(gZipStream))
					{
						decompressedData = reader.ReadToEnd();
					}
				}
			}

			return true;
		}
	}
}
