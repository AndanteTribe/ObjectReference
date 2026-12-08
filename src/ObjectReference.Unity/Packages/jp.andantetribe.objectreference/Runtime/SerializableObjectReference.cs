#nullable enable

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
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
        public ValueTask<T> LoadAsync(CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return new ValueTask<T>(Task.FromCanceled<T>(cancellationToken));
            }
            if (_value == null)
            {
                throw new NullReferenceException("Object reference is null.");
            }
            return new ValueTask<T>(_value);
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ValueTask<T> LoadAsync(IProgress<float> progress, CancellationToken cancellationToken)
        {
            if (progress is null)
            {
                throw new ArgumentNullException(nameof(progress));
            }
            if (cancellationToken.IsCancellationRequested)
            {
                return new ValueTask<T>(Task.FromCanceled<T>(cancellationToken));
            }
            if (_value == null)
            {
                throw new NullReferenceException("Object reference is null.");
            }
            try
            {
                progress.Report(1.0f);
            }
            catch (OperationCanceledException exception)
            {
                if (exception.CancellationToken.IsCancellationRequested)
                {
                    return new ValueTask<T>(Task.FromCanceled<T>(exception.CancellationToken));
                }

                var completion = new TaskCompletionSource<T>();
                _ = completion.TrySetCanceled(exception.CancellationToken);
                return new ValueTask<T>(completion.Task);
            }
            catch (Exception exception)
            {
                return new ValueTask<T>(Task.FromException<T>(exception));
            }
            return new ValueTask<T>(_value);
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose()
        {
        }
    }
}