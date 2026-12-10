// SPDX-License-Identifier: MPL-2.0

using BlackSharp.Core.Extensions;
using System.Globalization;
using System.Resources;

namespace BlackSharp.Core.Tests.Extensions
{
    /// <summary>
    /// Verifies guarded resource lookups.
    /// </summary>
    [TestClass]
    public sealed class ResourceManagerExtensionsTests
    {
        #region Public

        /// <summary>
        /// Checks argument validation. Verifies the returned value for present, missing and empty keys.
        /// </summary>
        [TestMethod]
        public void GetStringOrKeyValidatesArgumentsAndFallsBack()
        {
            // Arrange
            var manager = new TestResourceManager();
            var culture = CultureInfo.InvariantCulture;

            // Act and assert
            Assert.ThrowsExactly<ArgumentNullException>(() => ResourceManagerExtensions.GetStringOrKey(null, "Present", culture));
            Assert.AreEqual(string.Empty    , manager.GetStringOrKey(null        , culture));
            Assert.AreEqual(string.Empty    , manager.GetStringOrKey(string.Empty, culture));
            Assert.AreEqual("Missing"       , manager.GetStringOrKey("Missing"   , culture));
            Assert.AreEqual("Localized text", manager.GetStringOrKey("Present"   , culture));
        }

        #endregion

        #region Nested Types

        /// <summary>
        /// Provides one invariant resource value.
        /// </summary>
        private sealed class TestResourceManager : ResourceManager
        {
            #region Public

            /// <inheritdoc/>
            public override string GetString(string name, CultureInfo culture)
            {
                Assert.IsFalse(string.IsNullOrEmpty(name));
                Assert.AreEqual(CultureInfo.InvariantCulture, culture);

                return name == "Present" ? "Localized text" : null;
            }

            #endregion
        }

        #endregion
    }
}
