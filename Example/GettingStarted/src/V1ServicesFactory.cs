using VersionOne.SDK.APIClient;

namespace GettingStarted
{
    public class V1ServicesFactory
    {
        private IMetaModel _metaModel;

        public IServices CreateServices(string baseUrl, string accessToken)
        {
            var connector = V1Connector
                .WithInstanceUrl(baseUrl)
                .WithUserAgentHeader("GettingStarted", "1.0")
                .WithAccessToken(accessToken)
                .Build();
            var services = new Services(connector);
            _metaModel = services.Meta;

            return services;
        }

        public IMetaModel GetMetaModel()
        {
            return _metaModel;
        }
    }
}
