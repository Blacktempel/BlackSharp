// SPDX-License-Identifier: MPL-2.0

using BlackSharp.IO.Ports.Models;

namespace BlackSharp.IO.Ports.Tests;

/// <summary>
/// Verifies receive notifications with a simulated serial port.
/// </summary>
[TestClass]
public sealed class SerialPortDataReceivedTests
{
    #region Fields

    /// <summary>
    /// The maximum wait for a worker or event handler in a test.
    /// </summary>
    private static readonly TimeSpan s_waitTimeout = TimeSpan.FromSeconds(10);

    #endregion

    #region Public

    /// <summary>
    /// Verifies that a subscription delivers a notification for pending bytes.
    /// The bytes remain available to read after delivery.
    /// </summary>
    /// <param name="subscribeBeforeOpen">Whether the handler is attached before opening the port.</param>
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task DataReceivedLeavesPendingBytesAvailable(bool subscribeBeforeOpen)
    {
        // Arrange
        using var backend = new TestSerialPortBackend();
        using var port    = new SerialPort("Test", backend);
        var received      = new TaskCompletionSource<object>(TaskCreationOptions.RunContinuationsAsynchronously);

        var bytes  = new byte[] { 0x11, 0x22, 0x33 };
        var buffer = new byte[bytes.Length];

        EventHandler handler = (sender, _) => received.TrySetResult(sender);

        if (subscribeBeforeOpen)
        {
            port.DataReceived += handler;
        }

        // Act
        port.Open();
        backend.Receive(bytes);

        if (!subscribeBeforeOpen)
        {
            port.DataReceived += handler;
        }

        var eventSender = await received.Task.WaitAsync(s_waitTimeout);
        var pending     = port.BytesToRead;
        var read        = port.Read(buffer, 0, buffer.Length);

        // Assert
        Assert.AreSame(port, eventSender);

        Assert.AreEqual(bytes.Length, pending);
        Assert.AreEqual(bytes.Length, read);

        CollectionAssert.AreEqual(bytes, buffer);
    }

    /// <summary>
    /// Verifies that a removed handler is skipped for subsequent data.
    /// </summary>
    [TestMethod]
    public async Task DataReceivedSkipsUnsubscribedHandler()
    {
        // Arrange
        using var backend = new TestSerialPortBackend();
        using var port    = new SerialPort("Test", backend);
        var received      = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        int removedCalls  = 0;

        EventHandler removedHandler = (_, _) => Interlocked.Increment(ref removedCalls);

        port.DataReceived += removedHandler;
        port.DataReceived += (_, _) => received.TrySetResult(true);
        port.Open();

        // Act
        port.DataReceived -= removedHandler;
        backend.Receive(0x44);
        await received.Task.WaitAsync(s_waitTimeout);

        // Assert
        Assert.AreEqual(0, Volatile.Read(ref removedCalls));
    }

    /// <summary>
    /// Verifies that a receive handler can close the monitored port.
    /// </summary>
    [TestMethod]
    public async Task DataReceivedHandlerCanCloseAndReceiveAfterReopen()
    {
        // Arrange
        using var backend = new TestSerialPortBackend();
        using var port    = new SerialPort("Test", backend) { CloseTimeout = s_waitTimeout };

        var first  = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var second = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        int calls  = 0;

        port.DataReceived += (_, _) =>
        {
            var completion = Interlocked.Increment(ref calls) == 1 ? first : second;

            try
            {
                var data = port.ReadByte();
                port.Close();
                completion.TrySetResult(data);
            }
            catch (Exception exception)
            {
                completion.TrySetException(exception);
            }
        };

        // Act
        port.Open();
        backend.Receive(0x23);

        var firstByte    = await first.Task.WaitAsync(s_waitTimeout);
        var firstStopped = backend.MonitorsStopped;

        port.Open();
        backend.Receive(0x47);
        var secondByte = await second.Task.WaitAsync(s_waitTimeout);

        // Assert
        Assert.AreEqual(0x23, firstByte);
        Assert.AreEqual(0x47, secondByte);
        Assert.AreEqual(1, firstStopped);
        Assert.AreEqual(2, backend.MonitorsStopped);
        Assert.AreEqual(2, Volatile.Read(ref calls));

        Assert.IsFalse(port.IsOpen);
    }

    #endregion

    #region Nested Types

    /// <summary>
    /// Simulates native receive readiness.
    /// </summary>
    private sealed class TestSerialPortBackend : ISerialPortBackend, IDisposable
    {
        #region Fields

        /// <summary>
        /// Serializes access to the simulated input buffer.
        /// </summary>
        private readonly object _inputLock = new();

        /// <summary>
        /// Contains bytes pending a read.
        /// </summary>
        private readonly Queue<byte> _input = new();

        /// <summary>
        /// Signals new input to the receive monitor.
        /// </summary>
        private readonly AutoResetEvent _dataReady = new(false);

        /// <summary>
        /// Counts the receive monitors that have exited.
        /// </summary>
        private int _monitorsStopped;

        #endregion

        #region Properties

        /// <inheritdoc/>
        public bool IsOpen { get; private set; }

        /// <inheritdoc/>
        public int BytesToRead
        {
            get
            {
                lock (_inputLock)
                {
                    return _input.Count;
                }
            }
        }

        /// <summary>
        /// Gets the number of completed receive monitors.
        /// </summary>
        public int MonitorsStopped => Volatile.Read(ref _monitorsStopped);

        #endregion

        #region Public

        /// <inheritdoc/>
        public void Open(SerialPortSettings settings)
        {
            IsOpen = true;
        }

        /// <summary>
        /// Queues bytes and signals simulated native receive readiness.
        /// </summary>
        /// <param name="bytes">The bytes to queue.</param>
        public void Receive(params byte[] bytes)
        {
            lock (_inputLock)
            {
                // Queue each incoming byte for the next read.
                foreach (var value in bytes)
                {
                    _input.Enqueue(value);
                }

                _dataReady.Set();
            }
        }

        /// <inheritdoc/>
        public void MonitorReceivedData(SerialPortDataReceiver receiver)
        {
            var handles = new[] { receiver.CancellationToken.WaitHandle, _dataReady };

            try
            {
                // Report input signals until the port cancels this monitor.
                while (WaitHandle.WaitAny(handles) == 1)
                {
                    receiver.NotifyDataReceived();
                }
            }
            finally
            {
                Interlocked.Increment(ref _monitorsStopped);
            }
        }

        /// <inheritdoc/>
        public int Read(byte[] buffer, int offset, int count)
        {
            lock (_inputLock)
            {
                var available = Math.Min(count, _input.Count);

                // Copy queued bytes to the caller's buffer.
                for (int index = 0; index < available; ++index)
                {
                    buffer[offset + index] = _input.Dequeue();
                }

                return available;
            }
        }

        /// <inheritdoc/>
        public void DiscardInBuffer()
        {
            lock (_inputLock)
            {
                _input.Clear();
                _dataReady.Reset();
            }
        }

        /// <inheritdoc/>
        public void RequestAbort()
        {
        }

        /// <inheritdoc/>
        public void CloseCore()
        {
            DiscardInBuffer();
            IsOpen = false;
        }

        /// <inheritdoc/>
        public void Write(byte[] buffer, int offset, int count)
        {
            throw new NotSupportedException();
        }

        /// <inheritdoc/>
        public void DiscardOutBuffer()
        {
            throw new NotSupportedException();
        }

        /// <inheritdoc/>
        public void SetDtr(bool enabled)
        {
            throw new NotSupportedException();
        }

        /// <inheritdoc/>
        public void SetRts(bool enabled)
        {
            throw new NotSupportedException();
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            _dataReady.Dispose();
        }

        #endregion
    }

    #endregion
}
