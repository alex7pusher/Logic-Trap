using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;


namespace Modules.UISystem
{
	[UsedImplicitly]
	internal sealed class PrototypeProvider
	{
		private readonly int _capacity;

		private readonly Dictionary<Type, Component> _prototypes = new();
		private readonly Queue<Type>                 _order      = new();

		public PrototypeProvider (int capacity)
		{
			_capacity = capacity;
		}

		public UniTask<TScreen> GetScreenPrototype<TScreen> () where TScreen : UIScreen
		{
			return GetPrototype<TScreen>();
		}

		public UniTask<TDialog> GetDialogPrototype<TDialog> () where TDialog : UIDialog
		{
			return GetPrototype<TDialog>();
		}

		private async UniTask<TComponent> GetPrototype<TComponent> () where TComponent : Component
		{
			Type type = typeof(TComponent);

			if (TryGetCachedPrototype(out TComponent prototype))
				return prototype;

			if (Utils.TryGetAddressablesAutoKey(type, out string key) == false)
				throw new Exception($"'{type.Name}' is missing '{nameof(AddressableAutoKeyAttribute)}' attribute.");

			GameObject asset = await Addressables.LoadAssetAsync<GameObject>(key).ToUniTask();

			if (!asset)
				throw new Exception($"Asset '{key}' is missing.");

			if (asset.TryGetComponent(out prototype) == false)
				throw new Exception($"Asset '{asset.gameObject.name}' is missing '{type.Name}' component.");

			RegisterPrototype(prototype);

			// Addressables.Release(operationHandle);

			return prototype;
		}

		private bool TryGetCachedPrototype<TComponent> (out TComponent prototype) where TComponent : Component
		{
			if (_prototypes.TryGetValue(typeof(TComponent), out Component cachedPrototype))
			{
				prototype = (TComponent)cachedPrototype;
				return true;
			}

			prototype = null;
			return false;
		}

		private void RegisterPrototype<TComponent> (TComponent prototype) where TComponent : Component
		{
			Type type = typeof(TComponent);

			if (_prototypes.ContainsKey(type))
				return;

			if (_prototypes.Count >= _capacity)
			{
				Type oldestType = _order.Dequeue();
				_prototypes.Remove(oldestType);
			}

			_prototypes.Add(type, prototype);
			_order.Enqueue(type);
		}
	}
}
