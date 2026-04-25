using System;


namespace Modules.Analytics.Core
{
	public readonly struct AdapterId : IEquatable<AdapterId>
	{
		private readonly string _value;

		public AdapterId (string value)
		{
			_value = value;
		}

		public bool Equals (AdapterId other)
		{
			return _value == other._value;
		}

		public override bool Equals (object obj)
		{
			return obj is AdapterId other && Equals(other);
		}

		public override int GetHashCode ()
		{
			return _value.GetHashCode();
		}

		public override string ToString ()
		{
			return _value;
		}
	}
}
