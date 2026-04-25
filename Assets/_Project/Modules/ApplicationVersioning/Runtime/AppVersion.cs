using System;
using System.Text.RegularExpressions;
using JetBrains.Annotations;
using UnityEngine;


namespace Modules.ApplicationVersioning
{
	[PublicAPI]
	[Serializable]
	public sealed class AppVersion : IComparable<AppVersion>
	{
		public int Major {get;}
		public int Minor {get;}
		public int Patch {get;}

		public AppVersion (int major, int minor, int patch)
		{
			Major = major;
			Minor = minor;
			Patch = patch;
		}

		public static AppVersion Zero => new(0, 0, 0);

		public static AppVersion Current => Parse(Application.version);

		public static bool TryParse (string value, out AppVersion appVersion)
		{
			try
			{
				appVersion = Parse(value);

				return true;
			} catch (Exception)
			{
				appVersion = Zero;

				return false;
			}
		}

		public static AppVersion Parse (string value)
		{
			Regex regex = new Regex(@"^\d+\.\d+\.\d+$");

			if (regex.IsMatch(value) == false)
			{
				throw new FormatException($"Invalid app version format: {value}. Expected format: x.y.z. Provided value: {value}");
			}

			string[] parts = value.Split('.');

			return new AppVersion(
				int.Parse(parts[0]),
				int.Parse(parts[1]),
				int.Parse(parts[2])
			);
		}

		public static implicit operator string (AppVersion appVersion)
		{
			return appVersion.ToString();
		}

		public static bool operator > (AppVersion left, AppVersion right)
		{
			if (left.Major != right.Major)
			{
				return left.Major > right.Major;
			}

			if (left.Minor != right.Minor)
			{
				return left.Minor > right.Minor;
			}

			return left.Patch > right.Patch;
		}

		public static bool operator < (AppVersion left, AppVersion right)
		{
			if (left.Major != right.Major)
			{
				return left.Major < right.Major;
			}

			if (left.Minor != right.Minor)
			{
				return left.Minor < right.Minor;
			}

			return left.Patch < right.Patch;
		}

		public static bool operator >= (AppVersion left, AppVersion right)
		{
			if (left.Major != right.Major)
			{
				return left.Major > right.Major;
			}

			if (left.Minor != right.Minor)
			{
				return left.Minor > right.Minor;
			}

			return left.Patch >= right.Patch;
		}

		public static bool operator <= (AppVersion left, AppVersion right)
		{
			if (left.Major != right.Major)
			{
				return left.Major < right.Major;
			}

			if (left.Minor != right.Minor)
			{
				return left.Minor < right.Minor;
			}

			return left.Patch <= right.Patch;
		}

		public int CompareTo (AppVersion other)
		{
			if (this == other)
			{
				return 0;
			}

			return this > other ? 1 : -1;
		}

		public override string ToString ()
		{
			return $"{Major.ToString()}.{Minor.ToString()}.{Patch.ToString()}";
		}
	}
}
