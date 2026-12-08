// SPDX-License-Identifier: MPL-2.0

namespace BlackSharp.Core.Interop.Windows.Mutexes
{
    /// <summary>
    /// Mutex guard for automatic lock and unlock of a <see cref="WorldMutex"/> via <see cref="IDisposable"/>.
    /// </summary>
    public sealed class WorldMutexGuard : IDisposable
    {
        #region Constructor

        /// <summary>
        /// Constructs a new object and locks given mutex.
        /// </summary>
        /// <param name="worldMutex">Mutex to automatically lock and unlock.</param>
        /// <exception cref="ArgumentNullException"><paramref name="worldMutex"/> is <see langword="null"/>.</exception>
        public WorldMutexGuard(WorldMutex worldMutex)
        {
            _WorldMutex   = worldMutex ?? throw new ArgumentNullException(nameof(worldMutex));
            _LockAcquired = _WorldMutex.Lock();
        }

        /// <summary>
        /// Attempts to acquire the mutex with the specified timeout.
        /// </summary>
        /// <param name="worldMutex">The mutex to acquire.</param>
        /// <param name="timeoutMilliseconds">The wait limit in milliseconds. Use zero for an immediate attempt.</param>
        /// <exception cref="ArgumentNullException"><paramref name="worldMutex"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The timeout exceeds <see cref="int.MaxValue"/> for a managed mutex.
        /// </exception>
        public WorldMutexGuard(WorldMutex worldMutex, uint timeoutMilliseconds)
        {
            _WorldMutex   = worldMutex ?? throw new ArgumentNullException(nameof(worldMutex));
            _LockAcquired = _WorldMutex.Lock(timeoutMilliseconds);
        }

        #endregion

        #region Fields

        WorldMutex _WorldMutex;
        bool       _LockAcquired;

        #endregion

        #region Properties

        /// <summary>
        /// Gets whether the mutex was acquired successfully.
        /// </summary>
        public bool IsLockAcquired => _LockAcquired;

        #endregion

        #region Public

        /// <summary>
        /// Unlocks mutex which has been passed in constructor.
        /// </summary>
        public void Dispose()
        {
            if (!_LockAcquired)
            {
                return;
            }

            _LockAcquired = false;

            _WorldMutex.Unlock();
        }

        #endregion
    }
}
