using System;

namespace Clicket.Module;

/// <summary>
/// Runs timer, thread-pool and process-exit callbacks. They have no caller to catch for them, and an exception that leaves
/// one ends the whole host process, so it stops here.
/// </summary>
internal static class CallbackGuard
{
    /// <param name="onError">Told about the failure; what it throws itself is dropped, because nothing is left to report it to.</param>
    public static void Run(Action callback, Action<Exception> onError)
    {
        try
        {
            callback();
        }
        catch (Exception error)
        {
            try { onError(error); }
            catch (Exception) { }
        }
    }
}
