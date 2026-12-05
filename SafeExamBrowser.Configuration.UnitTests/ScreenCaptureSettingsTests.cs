using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SafeExamBrowser.Configuration.ConfigurationData;

namespace SafeExamBrowser.Configuration.UnitTests
{
    [TestClass]
    public class ScreenCaptureSettingsTests
    {
        [TestMethod]
        public void OmittedCaptureSettingKeepsScreenshotFeatureAvailable()
        {
            var settings = new DataValues().LoadDefaultSettings();

            new DataMapper().Map(new Dictionary<string, object>(), settings);

            Assert.IsTrue(settings.Security.AllowWindowCapture);
        }

        [TestMethod]
        public void ExplicitCaptureSettingPreservesExistingForkBehavior()
        {
            var settings = new DataValues().LoadDefaultSettings();

            new DataMapper().Map(new Dictionary<string, object> { { "allowScreenSharing", false } }, settings);

            Assert.IsTrue(settings.Security.AllowWindowCapture);
        }
    }
}
