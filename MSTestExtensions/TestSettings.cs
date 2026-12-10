using System;
using System.Configuration;

namespace VersionOne.SDK.MSTestExtensions
{
    /// <summary>
    /// Connection settings for tests that need a live instance. The V1_URL and V1_ACCESS_TOKEN
    /// environment variables win over the test project's App.config.
    /// </summary>
    public static class TestSettings
    {
        public static string V1Url => WithTrailingSlash(FromEnvironmentOrConfig("V1_URL", "V1Url"));

        public static string V1AccessToken => FromEnvironmentOrConfig("V1_ACCESS_TOKEN", "V1AccessToken");

        public static string V1UserName => ConfigurationManager.AppSettings["V1UserName"];

        public static string V1Password => ConfigurationManager.AppSettings["V1Password"];

        private static string FromEnvironmentOrConfig(string variable, string appSetting)
        {
            var value = Environment.GetEnvironmentVariable(variable);
            return string.IsNullOrWhiteSpace(value) ? ConfigurationManager.AppSettings[appSetting] : value;
        }

        private static string WithTrailingSlash(string url) =>
            string.IsNullOrEmpty(url) || url.EndsWith("/") ? url : url + "/";
    }
}
