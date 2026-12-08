#if ENABLE_ADDRESSABLES && ENABLE_UNITASK
#nullable enable

using System;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace ObjectReference
{
    internal interface IAddressableLoad<T> where T : UnityEngine.Object
    {
        ObjectLoadAwaitable<T>.Awaiter BeginLoad(IProgress<float>? progress, CancellationToken cancellationToken);
        void EndLoad(int generation, bool succeeded);
    }

    internal struct AddressableLoad
    {
        private int _generation;
        private int _pending;
        private bool _hasResult;

        public ObjectLoadAwaitable<T>.Awaiter GetAwaiter<T>(
            IAddressableLoad<T> loader, AsyncOperationHandle<T> handle, IProgress<float>? progress, CancellationToken cancellationToken)
            where T : UnityEngine.Object
        {
            if (handle.IsValid() && handle.Status == AsyncOperationStatus.Succeeded)
            {
                _hasResult = true;
                return new ObjectLoadAwaitable<T>.Awaiter(new ValueTask<T>(handle.Result), progress);
            }

            var generation = _generation;
            _pending++;
            try
            {
                var awaiter = handle.ToUniTask(progress: progress, cancellationToken: cancellationToken).GetAwaiter();
                return new ObjectLoadAwaitable<T>.Awaiter(awaiter, loader, generation, progress);
            }
            catch
            {
                loader.EndLoad(generation, false);
                throw;
            }
        }

        public bool ShouldRelease(int generation, bool succeeded)
        {
            if (generation != _generation)
            {
                return false;
            }

            _hasResult |= succeeded;
            return --_pending == 0 && !_hasResult;
        }

        public void Reset()
        {
            _generation++;
            _pending = 0;
            _hasResult = false;
        }
    }
}
#endif