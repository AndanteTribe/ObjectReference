#nullable enable

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace ObjectReference
{
    [Serializable]
    internal sealed class SerializableObjectReference<T> : IObjectReference<T> where T : UnityEngine.Object
    {
        [SerializeField]
        private T _value = null!;

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ObjectLoadAwaitable<T> LoadAsync(CancellationToken cancellationToken) => Load(null, cancellationToken);

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ObjectLoadAwaitable<T> LoadAsync(IProgress<float> progress, CancellationToken cancellationToken)
        {
            if (progress is null)
            {
                throw new ArgumentNullException(nameof(progress));
            }
            return Load(progress, cancellationToken);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private ObjectLoadAwaitable<T> Load(IProgress<float>? progress, CancellationToken cancellationToken)
        {
            if (!cancellationToken.IsCancellationRequested && _value == null)
            {
                throw new NullReferenceException("Object reference is null.");
            }
            return new ObjectLoadAwaitable<T>(_value, progress, cancellationToken);
        }

        /// <inheritdoc />
        public void Dispose()
        {
        }
    }
}