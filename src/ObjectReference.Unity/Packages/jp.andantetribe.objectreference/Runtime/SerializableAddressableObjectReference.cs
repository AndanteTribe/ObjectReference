#if ENABLE_ADDRESSABLES && ENABLE_UNITASK
#nullable enable

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace ObjectReference
{
    [Serializable]
    internal sealed class SerializableAddressableObjectReference<T> : IObjectReference<T>, IAddressableLoad<T> where T : UnityEngine.Object
    {
        [SerializeField]
        private AssetReferenceT<T> _value = null!;

        private AddressableLoad _load;

        /// <inheritdoc />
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
            var operation = _value.OperationHandle;
            var handle = operation.IsValid() ? operation.Convert<T>() : _value.LoadAssetAsync<T>();
            return _load.GetAwaiter(this, handle, progress, cancellationToken);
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
            _load.Reset();
            if (_value != null && _value.OperationHandle.IsValid())
            {
                _value.ReleaseAsset();
            }
        }
    }
}

#endif