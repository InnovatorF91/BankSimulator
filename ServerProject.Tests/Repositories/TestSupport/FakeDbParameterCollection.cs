using System.Collections;
using System.Data.Common;

namespace ServerProject.Tests.Repositories.TestSupport
{
	internal sealed class FakeDbParameterCollection
		: DbParameterCollection
	{
		private readonly List<DbParameter> _items = new();

		public override int Count => _items.Count;

		public override object SyncRoot
			=> ((ICollection)_items).SyncRoot;

		public override bool IsFixedSize => false;

		public override bool IsReadOnly => false;

		public override bool IsSynchronized => false;

		public override int Add(object value)
		{
			_items.Add(RequireParameter(value));
			return _items.Count - 1;
		}

		public override void AddRange(Array values)
		{
			foreach (var value in values)
			{
				Add(value!);
			}
		}

		public override void Clear()
		{
			_items.Clear();
		}

		public override bool Contains(object value)
		{
			return value is DbParameter parameter
				&& _items.Contains(parameter);
		}

		public override bool Contains(string value)
		{
			return IndexOf(value) >= 0;
		}

		public override void CopyTo(Array array, int index)
		{
			((ICollection)_items).CopyTo(array, index);
		}

		public override IEnumerator GetEnumerator()
		{
			return _items.GetEnumerator();
		}

		public override int IndexOf(object value)
		{
			return value is DbParameter parameter
				? _items.IndexOf(parameter)
				: -1;
		}

		public override int IndexOf(string parameterName)
		{
			return _items.FindIndex(parameter =>
				string.Equals(
					parameter.ParameterName,
					parameterName,
					StringComparison.OrdinalIgnoreCase));
		}

		public override void Insert(int index, object value)
		{
			_items.Insert(index, RequireParameter(value));
		}

		public override void Remove(object value)
		{
			if (value is DbParameter parameter)
			{
				_items.Remove(parameter);
			}
		}

		public override void RemoveAt(int index)
		{
			_items.RemoveAt(index);
		}

		public override void RemoveAt(string parameterName)
		{
			RemoveAt(RequireIndex(parameterName));
		}

		protected override DbParameter GetParameter(int index)
		{
			return _items[index];
		}

		protected override DbParameter GetParameter(
			string parameterName)
		{
			return GetParameter(RequireIndex(parameterName));
		}

		protected override void SetParameter(
			int index,
			DbParameter value)
		{
			_items[index] = value;
		}

		protected override void SetParameter(
			string parameterName,
			DbParameter value)
		{
			SetParameter(RequireIndex(parameterName), value);
		}

		private int RequireIndex(string parameterName)
		{
			var index = IndexOf(parameterName);

			if (index < 0)
			{
				throw new IndexOutOfRangeException(
					$"Parameter not found: {parameterName}");
			}

			return index;
		}

		private static DbParameter RequireParameter(object value)
		{
			return value as DbParameter
				?? throw new ArgumentException(
					"The value must be a DbParameter.",
					nameof(value));
		}
	}
}