// SPDX-License-Identifier: MPL-2.0

using System.Diagnostics;

namespace BlackSharp.IO.Ports;

/// <summary>
/// Delivers receive notifications for one open serial port session.
/// </summary>
internal sealed class SerialPortDataReceiver
{
    #region Constructor

    /// <summary>
    /// Starts the native receive monitor for the supplied session.
    /// </summary>
    /// <param name="port">The port that receives notifications.</param>
    /// <param name="backend">The open backend to monitor.</param>
    internal SerialPortDataReceiver(SerialPort port, ISerialPortBackend backend)
    {
        _port             = port;
        _backend          = backend;
        CancellationToken = _stop.Token;

        _worker = new Thread(MonitorReceivedData)
        {
            IsBackground = true,
            Name         = nameof(SerialPortDataReceiver),
        };

        try
        {
            _worker.Start();
        }
        catch
        {
            _stop.Dispose();

            throw;
        }
    }

    #endregion

    #region Fields

    /// <summary>
    /// The port that owns this receive session.
    /// </summary>
    private readonly SerialPort _port;

    /// <summary>
    /// The backend to monitor for receive notifications.
    /// </summary>
    private readonly ISerialPortBackend _backend;

    /// <summary>
    /// The thread that waits for native receive notifications.
    /// </summary>
    private readonly Thread _worker;

    /// <summary>
    /// Signals the native wait to stop.
    /// </summary>
    private readonly CancellationTokenSource _stop = new CancellationTokenSource();

    /// <summary>
    /// Indicates that at least one notification is awaiting dispatch.
    /// </summary>
    private int _notificationPending;

    /// <summary>
    /// Indicates that the session already has a queued or active dispatcher.
    /// </summary>
    private int _dispatcherPending;

    #endregion

    #region Properties

    /// <summary>
    /// Gets the cancellation token for the native receive wait.
    /// </summary>
    internal CancellationToken CancellationToken { get; }

    #endregion

    #region Internal

    /// <summary>
    /// Requests a notification for the current receive session.
    /// </summary>
    internal void NotifyDataReceived()
    {
        if (CancellationToken.IsCancellationRequested || !_port.HasDataReceivedHandlers(this))
        {
            return;
        }

        Interlocked.Exchange(ref _notificationPending, 1);
        QueueDispatch();
    }

    /// <summary>
    /// Cancels the native wait and waits for the monitor to release the backend.
    /// </summary>
    internal void StopAndWait()
    {
        _stop.Cancel();
        _worker.Join();
        _stop.Dispose();
    }

    #endregion

    #region Private

    /// <summary>
    /// Runs the backend's receive monitor.
    /// </summary>
    private void MonitorReceivedData()
    {
        try
        {
            _backend.MonitorReceivedData(this);
        }
        catch (Exception exception)
        {
            if (!CancellationToken.IsCancellationRequested)
            {
                Trace.TraceError("Serial receive monitoring stopped: {0}", exception);
            }
        }
    }

    /// <summary>
    /// Schedules at most one dispatcher for this session.
    /// </summary>
    private void QueueDispatch()
    {
        if (Interlocked.CompareExchange(ref _dispatcherPending, 1, 0) != 0)
        {
            return;
        }

        // Keep user callbacks off the native wait thread so a callback can close the port.
        ThreadPool.UnsafeQueueUserWorkItem(static state => ((SerialPortDataReceiver)state).Dispatch(), this);
    }

    /// <summary>
    /// Dispatches a coalesced notification. Schedules another if new data arrived during dispatch.
    /// </summary>
    private void Dispatch()
    {
        Interlocked.Exchange(ref _notificationPending, 0);

        try
        {
            if (!CancellationToken.IsCancellationRequested)
            {
                _port.DispatchDataReceived(this);
            }
        }
        finally
        {
            Volatile.Write(ref _dispatcherPending, 0);

            if (!CancellationToken.IsCancellationRequested && Volatile.Read(ref _notificationPending) != 0)
            {
                QueueDispatch();
            }
        }
    }

    #endregion
}
