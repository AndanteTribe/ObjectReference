#nullable enable

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace ObjectReference
{
    internal static class LoadResult
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ValueTask<T> FromCanceled<T>(CancellationToken cancellationToken) =>
            new ValueTask<T>(Task.FromCanceled<T>(cancellationToken));

        public static ValueTask<T> ReportCompletion<T>(T value, IProgress<float> progress)
        {
            try
            {
                progress.Report(1.0f);
                return new ValueTask<T>(value);
            }
            catch (OperationCanceledException exception)
            {
                if (exception.CancellationToken.IsCancellationRequested)
                {
                    return FromCanceled<T>(exception.CancellationToken);
                }

                // Match the async load path even if a callback throws with a default token.
                var completion = new TaskCompletionSource<T>();
                _ = completion.TrySetCanceled(exception.CancellationToken);
                return new ValueTask<T>(completion.Task);
            }
            catch (Exception exception)
            {
                return new ValueTask<T>(Task.FromException<T>(exception));
            }
        }
    }
}