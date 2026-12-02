// SPDX-License-Identifier: MPL-2.0

using Tmds.DBus.Protocol;

namespace BlackSharp.UI.Avalonia.Platform.Linux
{
    /// <summary>
    /// Owns a GlobalShortcuts portal session and its signal subscriptions.
    /// </summary>
    internal sealed class WaylandHotKeySession : IDisposable
    {
        #region Constructor

        /// <summary>
        /// Starts a portal session for the supplied set of bindings.
        /// </summary>
        /// <param name="parentWindow">The portal window identifier, or an empty string.</param>
        /// <param name="bindings">The shortcuts requested from the portal.</param>
        /// <param name="listener">The receiver for shortcut activations and portal errors.</param>
        public WaylandHotKeySession(
            string parentWindow, IReadOnlyList<LinuxHotKeyBinding> bindings, ILinuxHotKeySessionListener listener)
        {
            var address = DBusAddress.Session ?? throw new InvalidOperationException("The desktop session bus is not available.");

            _connection = new DBusConnection(address);

            _ = RunAsync(parentWindow, bindings, listener);
        }

        #endregion

        #region Fields

        /// <summary>
        /// Names the desktop portal on the session bus.
        /// </summary>
        private const string Destination = "org.freedesktop.portal.Desktop";

        /// <summary>
        /// Identifies the desktop portal object.
        /// </summary>
        private const string PortalPath = "/org/freedesktop/portal/desktop";

        /// <summary>
        /// Names the interface that creates sessions and binds shortcuts.
        /// </summary>
        private const string ShortcutsInterface = "org.freedesktop.portal.GlobalShortcuts";

        /// <summary>
        /// Names the interface that signals request results.
        /// </summary>
        private const string RequestInterface = "org.freedesktop.portal.Request";

        /// <summary>
        /// Names the interface that signals portal session closure.
        /// </summary>
        private const string SessionInterface = "org.freedesktop.portal.Session";

        /// <summary>
        /// Names the portal method that opens a shortcut session.
        /// </summary>
        private const string CreateSessionMethod = "CreateSession";

        /// <summary>
        /// Names the portal method that binds shortcuts to a session.
        /// </summary>
        private const string BindShortcutsMethod = "BindShortcuts";

        /// <summary>
        /// Owns the D-Bus connection for the portal session.
        /// </summary>
        private readonly DBusConnection _connection;

        /// <summary>
        /// Indicates whether the connection has been disposed.
        /// </summary>
        private int _disposed;

        #endregion

        #region Public

        /// <summary>
        /// Disconnects the session bus connection. The portal releases sessions owned by that connection.
        /// </summary>
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
            {
                _connection.Dispose();
            }
        }

        #endregion

        #region Private

        /// <summary>
        /// Creates the portal session, watches it and submits the shortcut batch.
        /// </summary>
        /// <param name="parentWindow">The portal window identifier.</param>
        /// <param name="bindings">The shortcuts to bind.</param>
        /// <param name="listener">The receiver for shortcut activations and portal errors.</param>
        private async Task RunAsync(
            string parentWindow, IReadOnlyList<LinuxHotKeyBinding> bindings, ILinuxHotKeySessionListener listener)
        {
            try
            {
                await _connection.ConnectAsync().ConfigureAwait(false);

                var options = await RequestAsync(parentWindow, bindings).ConfigureAwait(false);

                if (!options.TryGetValue("session_handle", out var handle))
                {
                    throw new InvalidOperationException("The desktop portal did not return a shortcut session.");
                }

                var sessionPath = handle.GetString();

                await _connection.AddMatchAsync(
                    new MatchRule
                    {
                        Type      = MessageType.Signal,
                        Sender    = Destination,
                        Path      = PortalPath,
                        Interface = ShortcutsInterface,
                        Member    = "Activated",
                    },
                    static (message, _) => ReadActivation(message),
                    notification =>
                    {
                        if (notification.HasValue && notification.Value.Session == sessionPath)
                        {
                            listener.OnActivated(notification.Value.ID);
                        }
                        else if (notification.IsCompletion && Volatile.Read(ref _disposed) == 0)
                        {
                            listener.OnRegistrationFailed(notification.CompletionReason ??
                                new InvalidOperationException("The desktop portal stopped sending shortcut activations."));
                        }
                    },
                    false,
                    ObserverFlags.EmitOnConnectionClosed | ObserverFlags.EmitOnReaderFailed).ConfigureAwait(false);

                await _connection.AddMatchAsync(
                    new MatchRule
                    {
                        Type      = MessageType.Signal,
                        Sender    = Destination,
                        Path      = sessionPath,
                        Interface = SessionInterface,
                        Member    = "Closed",
                    },
                    notification =>
                    {
                        if (!notification.IsCompletion && Volatile.Read(ref _disposed) == 0)
                        {
                            listener.OnRegistrationFailed(new InvalidOperationException("The desktop portal closed the shortcut session."));
                        }
                    },
                    false).ConfigureAwait(false);

                var result = await RequestAsync(parentWindow, bindings, sessionPath).ConfigureAwait(false);

                var boundIDs = GetBoundIDs(result);

                // Report each requested shortcut omitted from the portal's binding result.
                foreach (var binding in bindings)
                {
                    if (!boundIDs.Contains(binding.ID))
                    {
                        listener.OnRegistrationFailed(new InvalidOperationException($"The desktop portal did not bind hot key '{binding.ID}'."));
                    }
                }
            }
            catch (Exception error)
            {
                if (Volatile.Read(ref _disposed) == 0)
                {
                    listener.OnRegistrationFailed(error);
                }

                Dispose();
            }
        }

        /// <summary>
        /// Sends a portal request and waits for its response.
        /// </summary>
        /// <param name="parentWindow">The portal window identifier used to bind shortcuts.</param>
        /// <param name="bindings">The shortcuts to bind to an existing session.</param>
        /// <param name="sessionPath">The portal session object path. Pass <see langword="null"/> to create a session.</param>
        /// <returns>The portal's successful response dictionary.</returns>
        private async Task<Dictionary<string, VariantValue>> RequestAsync(
            string parentWindow, IReadOnlyList<LinuxHotKeyBinding> bindings, string sessionPath = null)
        {
            var method     = sessionPath == null ? CreateSessionMethod : BindShortcutsMethod;
            var token      = "blacksharp_" + Guid.NewGuid().ToString("N");
            var sender     = _connection.UniqueName.TrimStart(':').Replace('.', '_');
            var path       = $"{PortalPath}/request/{sender}/{token}";
            var completion = new TaskCompletionSource<Dictionary<string, VariantValue>>(TaskCreationOptions.RunContinuationsAsynchronously);

            using var observer = await _connection.AddMatchAsync(
                new MatchRule
                {
                    Type      = MessageType.Signal,
                    Sender    = Destination,
                    Interface = RequestInterface,
                    Member    = "Response",
                    Path      = path,
                },
                static (message, _) => ReadResponse(message),
                notification =>
                {
                    if (notification.HasValue)
                    {
                        var response = notification.Value;

                        if (response.Code == 0)
                        {
                            completion.TrySetResult(response.Options);
                        }
                        else
                        {
                            completion.TrySetException(new InvalidOperationException(
                                $"The desktop portal rejected {method} (response {response.Code})."));
                        }
                    }
                    else if (notification.IsCompletion)
                    {
                        completion.TrySetException(notification.CompletionReason ??
                            new InvalidOperationException("The portal request ended without a response."));
                    }
                },
                false,
                ObserverFlags.EmitOnConnectionClosed | ObserverFlags.EmitOnReaderFailed).ConfigureAwait(false);

            var request = sessionPath == null
                ? CreateSessionMessage(token)
                : CreateBindMessage(token, sessionPath, parentWindow, bindings);

            var returnedPath = await _connection.CallMethodAsync(
                request, static (message, _) => message.GetBodyReader().ReadObjectPathAsString()).ConfigureAwait(false);

            if (!string.Equals(path, returnedPath, StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"The desktop portal returned an unexpected {method} request path.");
            }

            return await completion.Task.WaitAsync(TimeSpan.FromMinutes(5)).ConfigureAwait(false);
        }

        /// <summary>
        /// Encodes the CreateSession request with a request token and a session token.
        /// </summary>
        /// <param name="token">The request token.</param>
        /// <returns>The encoded method call.</returns>
        private MessageBuffer CreateSessionMessage(string token)
        {
            using var writer = _connection.GetMessageWriter();
            writer.WriteMethodCallHeader(Destination, PortalPath, ShortcutsInterface, CreateSessionMethod, "a{sv}");

            writer.WriteDictionary(new Dictionary<string, VariantValue>
            {
                ["handle_token"]         = token,
                ["session_handle_token"] = "session_" + Guid.NewGuid().ToString("N"),
            });

            return writer.CreateMessage();
        }

        /// <summary>
        /// Encodes the BindShortcuts request with the preferred trigger for each shortcut.
        /// </summary>
        /// <param name="token">The request token.</param>
        /// <param name="sessionPath">The portal session object path.</param>
        /// <param name="parentWindow">The portal window identifier.</param>
        /// <param name="bindings">The shortcuts to bind.</param>
        /// <returns>The encoded method call.</returns>
        private MessageBuffer CreateBindMessage(
            string token, string sessionPath, string parentWindow, IReadOnlyList<LinuxHotKeyBinding> bindings)
        {
            using var writer = _connection.GetMessageWriter();
            writer.WriteMethodCallHeader(Destination, PortalPath, ShortcutsInterface, BindShortcutsMethod, "oa(sa{sv})sa{sv}");
            writer.WriteObjectPath(sessionPath);

            var shortcuts = writer.WriteArrayStart(DBusType.Struct);

            // Write the ID, description and trigger for each requested shortcut.
            foreach (var binding in bindings)
            {
                writer.WriteStructureStart();
                writer.WriteString(binding.ID);

                writer.WriteDictionary(new Dictionary<string, VariantValue>
                {
                    ["description"]       = binding.Description,
                    ["preferred_trigger"] = binding.PortalTrigger,
                });
            }

            writer.WriteArrayEnd(shortcuts);
            writer.WriteString(parentWindow);

            writer.WriteDictionary(new Dictionary<string, VariantValue>
            {
                ["handle_token"] = token,
            });

            return writer.CreateMessage();
        }

        /// <summary>
        /// Reads the result code and options from a request response.
        /// </summary>
        /// <param name="message">The portal response signal.</param>
        /// <returns>The decoded response.</returns>
        private static PortalResponse ReadResponse(Message message)
        {
            var reader = message.GetBodyReader();

            return new PortalResponse(reader.ReadUInt32(), reader.ReadDictionaryOfStringToVariantValue());
        }

        /// <summary>
        /// Reads the session path and shortcut ID from an activation signal.
        /// </summary>
        /// <param name="message">The portal activation signal.</param>
        /// <returns>The activated shortcut and its session.</returns>
        private static PortalActivation ReadActivation(Message message)
        {
            var reader = message.GetBodyReader();

            return new PortalActivation(reader.ReadObjectPathAsString(), reader.ReadString());
        }

        /// <summary>
        /// Extracts the IDs of shortcuts accepted by the portal.
        /// </summary>
        /// <param name="response">The BindShortcuts response options.</param>
        /// <returns>The set of accepted shortcut IDs.</returns>
        private static HashSet<string> GetBoundIDs(Dictionary<string, VariantValue> response)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);

            if (response.TryGetValue("shortcuts", out var shortcuts))
            {
                // Read the ID from each returned shortcut structure.
                for (int index = 0; index < shortcuts.Count; ++index)
                {
                    ids.Add(shortcuts.GetItem(index).GetItem(0).GetString());
                }
            }

            return ids;
        }

        #endregion

        #region Nested Types

        /// <summary>
        /// Stores the result of a portal request.
        /// </summary>
        /// <param name="Code">The portal response code.</param>
        /// <param name="Options">The response options.</param>
        private readonly record struct PortalResponse(uint Code, Dictionary<string, VariantValue> Options);

        /// <summary>
        /// Identifies a shortcut activation from a portal session.
        /// </summary>
        /// <param name="Session">The portal session object path.</param>
        /// <param name="ID">The application shortcut ID.</param>
        private readonly record struct PortalActivation(string Session, string ID);

        #endregion
    }
}
