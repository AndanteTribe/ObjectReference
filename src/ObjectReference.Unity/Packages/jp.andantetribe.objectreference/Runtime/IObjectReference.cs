#nullable enable

using System;
using System.Threading;

namespace ObjectReference
{
    /// <summary>
    /// Interface for object reference.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IObjectReference<T> : IDisposable where T : UnityEngine.Object
    {
        /// <summary>
        /// Prepares the load. Await the returned operation once on the Unity main thread.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        ObjectLoadAwaitable<T> LoadAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Prepares the load with progress reporting. Await the returned operation once on the Unity main thread.
        /// </summary>
        /// <param name="progress">Progress callback.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        ObjectLoadAwaitable<T> LoadAsync(IProgress<float> progress, CancellationToken cancellationToken);
    }
}