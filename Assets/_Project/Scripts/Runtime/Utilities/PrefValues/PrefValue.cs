using JetBrains.Annotations;

namespace SeekAndSort.Runtime.Utilities.PrefValues
{
	[PublicAPI]
	public abstract class PrefValue<T>
	{
		protected readonly string Key;
		protected readonly T      DefaultValue;

		protected PrefValue (string key, T defaultValue)
		{
			Key          = key;
			DefaultValue = defaultValue;
		}

		public T Value
		{
			get => RetrieveValue();
			set => StoreValue(value);
		}

		private PrefValue () {}

		public static implicit operator T (PrefValue<T> prefValue)
		{
			return prefValue.Value;
		}

		public void SetToDefault ()
		{
			Value = DefaultValue;
		}

		protected abstract T RetrieveValue ();

		protected abstract void StoreValue (T value);

		public override string ToString ()
		{
			return Value.ToString();
		}

		public override int GetHashCode ()
		{
			return Value.GetHashCode();
		}
	}
}
