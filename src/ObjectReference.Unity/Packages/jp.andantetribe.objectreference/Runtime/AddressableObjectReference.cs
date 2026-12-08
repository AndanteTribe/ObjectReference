#if ENABLE_ADDRESSABLES && ENABLE_UNITASK
#nullable enable

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace ObjectReference
{
    /// <summary>
    /// Object references using Addressable addresses.
    /// </summary>
    /// <example>
    /// <code>
    /// <![CDATA[
    /// using System.Threading;
    /// using Cysharp.Threading.Tasks;
    /// using ObjectReference;
    /// using UnityEngine;
    ///
    /// public class SimpleAddressableSample : MonoBehaviour
    /// {
    ///     // Addressable address of the prefab. Make sure to set the address in the Addressable Asset settings.
    ///     private readonly IObjectReference<GameObject> _reference
    ///         = new AddressableObjectReference<GameObject>("assets/prefabs/MyPrefab.prefab");
    ///
    ///     private async UniTask Start()
    ///     {
    ///         // Load the prefab asynchronously.
    ///         var prefab = await _reference.LoadAsync(destroyCancellationToken);
    ///         var instance = Instantiate(prefab, Vector3.zero, Quaternion.identity);
    ///     }
    ///
    ///     private void OnDestroy()
    ///     {
    ///         _reference.Dispose();
    ///     }
    /// }
    /// ]]>
    /// </code>
    /// </example>
    /// <typeparam name="T"></typeparam>
    public sealed class AddressableObjectReference<T> : IObjectReference<T>, IAddressableLoad<T> where T : UnityEngine.Object
    {
        private readonly string _address;
        private AsyncOperationHandle<T> _handle;
        private AddressableLoad _load;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public AddressableObjectReference(string address) => _address = address ?? throw new ArgumentNullException(nameof(address), "Address cannot be null.");

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ObjectLoadAwaitable<T> LoadAsync(CancellationToken cancellationToken) =>
            new(this, null, cancellationToken);

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ObjectLoadAwaitable<T> LoadAsync(IProgress<float> progress, CancellationToken cancellationToken)
        {
            if (progress is null)
            {
                throw new ArgumentNullException(nameof(progress));
            }
            return new ObjectLoadAwaitable<T>(this, progress, cancellationToken);
        }

        ObjectLoadAwaitable<T>.Awaiter IAddressableLoad<T>.BeginLoad(IProgress<float>? progress, CancellationToken cancellationToken)
        {
            if (!_handle.IsValid())
            {
                _handle = Addressables.LoadAssetAsync<T>(_address);
            }
            return _load.GetAwaiter(this, _handle, progress, cancellationToken);
        }

        void IAddressableLoad<T>.EndLoad(int generation, bool succeeded)
        {
            if (_load.ShouldRelease(generation, succeeded))
            {
                Dispose();
            }
        }

        /// <inheritdoc />
        public void Dispose()
        {
            var handle = _handle;
            _handle = default;
            _load.Reset();
            if (handle.IsValid())
            {
                handle.Release();
            }
        }
    }
}

#endif