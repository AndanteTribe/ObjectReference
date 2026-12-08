#nullable enable

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
#if ENABLE_ADDRESSABLES && ENABLE_UNITASK
using Cysharp.Threading.Tasks;
#endif

namespace ObjectReference
{
    /// <summary>
    /// A single-use object load. Await it once on the Unity main thread.
    /// </summary>
    public readonly struct ObjectLoadAwaitable<T> where T : UnityEngine.Object
    {
        private readonly ValueTask<T> _value;
        private readonly CancellationToken _cancellationToken;
        private readonly IProgress<float>? _progress;
#if ENABLE_ADDRESSABLES && ENABLE_UNITASK
        private readonly IAddressableLoad<T>? _loader;
#endif

        /// <summary>
        /// Wraps the operation returned by a custom reference implementation.
        /// </summary>
        public ObjectLoadAwaitable(ValueTask<T> operation) : this()
        {
            _value = operation;
        }

        internal ObjectLoadAwaitable(T value, IProgress<float>? progress, CancellationToken cancellationToken) : this()
        {
            _value = new ValueTask<T>(value);
            _progress = progress;
            _cancellationToken = cancellationToken;
        }

#if ENABLE_ADDRESSABLES && ENABLE_UNITASK
        internal ObjectLoadAwaitable(IAddressableLoad<T> loader, IProgress<float>? progress, CancellationToken cancellationToken) : this()
        {
            _loader = loader;
            _progress = progress;
            _cancellationToken = cancellationToken;
        }
#endif

        /// <summary>
        /// Begins the load, unless the token is already canceled.
        /// </summary>
        public Awaiter GetAwaiter()
        {
            if (_cancellationToken.IsCancellationRequested)
            {
                return new Awaiter(default(ValueTask<T>), null, _cancellationToken);
            }
#if ENABLE_ADDRESSABLES && ENABLE_UNITASK
            if (_loader != null)
            {
                return _loader.BeginLoad(_progress, _cancellationToken);
            }
#endif
            return new Awaiter(_value, _progress);
        }

        /// <summary>
        /// Awaits the loaded object and performs completion handling.
        /// </summary>
        public readonly struct Awaiter : ICriticalNotifyCompletion
        {
            private readonly ValueTaskAwaiter<T> _awaiter;
            private readonly CancellationToken _cancellationToken;
            private readonly IProgress<float>? _progress;
#if ENABLE_ADDRESSABLES && ENABLE_UNITASK
            private readonly UniTask<T>.Awaiter _addressableAwaiter;
            private readonly IAddressableLoad<T>? _loader;
            private readonly int _generation;
#endif

            internal Awaiter(ValueTask<T> value, IProgress<float>? progress, CancellationToken cancellationToken = default) : this()
            {
                _awaiter = value.GetAwaiter();
                _progress = progress;
                _cancellationToken = cancellationToken;
            }

#if ENABLE_ADDRESSABLES && ENABLE_UNITASK
            internal Awaiter(UniTask<T>.Awaiter awaiter, IAddressableLoad<T> loader, int generation, IProgress<float>? progress) : this()
            {
                _addressableAwaiter = awaiter;
                _loader = loader;
                _generation = generation;
                _progress = progress;
            }
#endif

            /// <summary>
            /// Gets whether the load can be consumed without waiting.
            /// </summary>
            public bool IsCompleted =>
#if ENABLE_ADDRESSABLES && ENABLE_UNITASK
                _loader != null ? _addressableAwaiter.IsCompleted :
#endif
                _awaiter.IsCompleted;

            /// <summary>
            /// Registers a continuation for the load.
            /// </summary>
            public void OnCompleted(Action continuation)
            {
#if ENABLE_ADDRESSABLES && ENABLE_UNITASK
                if (_loader != null)
                {
                    _addressableAwaiter.OnCompleted(continuation);
                    return;
                }
#endif
                _awaiter.OnCompleted(continuation);
            }

            /// <summary>
            /// Registers a continuation without flowing execution context.
            /// </summary>
            public void UnsafeOnCompleted(Action continuation)
            {
#if ENABLE_ADDRESSABLES && ENABLE_UNITASK
                if (_loader != null)
                {
                    _addressableAwaiter.UnsafeOnCompleted(continuation);
                    return;
                }
#endif
                _awaiter.UnsafeOnCompleted(continuation);
            }

            /// <summary>
            /// Gets the loaded object, or throws if the load failed or was canceled.
            /// </summary>
            public T GetResult()
            {
                _cancellationToken.ThrowIfCancellationRequested();

                T result;
#if ENABLE_ADDRESSABLES && ENABLE_UNITASK
                if (_loader != null)
                {
                    var succeeded = false;
                    try
                    {
                        result = _addressableAwaiter.GetResult();
                        succeeded = true;
                    }
                    finally
                    {
                        _loader.EndLoad(_generation, succeeded);
                    }
                }
                else
#endif
                {
                    result = _awaiter.GetResult();
                }

                _progress?.Report(1.0f);
                return result;
            }
        }
    }
}