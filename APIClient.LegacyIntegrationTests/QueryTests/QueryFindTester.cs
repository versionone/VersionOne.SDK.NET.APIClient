using Microsoft.VisualStudio.TestTools.UnitTesting;
using VersionOne.SDK.MSTestExtensions;

namespace VersionOne.SDK.APIClient.IntegrationTests.QueryTests
{
    [TestClass]
    public class QueryFindTester
    {
        private IMetaModel _metaModel;
        private IServices _services;

        [TestInitialize]
        public void TestFixtureSetup()
        {
            string username = TestSettings.V1UserName;
            string password = TestSettings.V1Password;
            string metaUrl = TestSettings.V1Url + "meta.v1/";
            string dataUrl = TestSettings.V1Url + "rest-1.v1/";

            var metaConnector = new VersionOneAPIConnector(metaUrl);
            var dataConnector = new VersionOneAPIConnector(dataUrl)
                .WithVersionOneUsernameAndPassword(username, password);

            _metaModel = new MetaModel(metaConnector);
            _services = new Services(_metaModel, dataConnector);
        }

        [TestMethod]
        public void FindMemberTest()
        {
            var memberType = _metaModel.GetAssetType("Member");
            var memberQuery = new Query(memberType);
            var userNameAttr = memberType.GetAttributeDefinition("Username");
            memberQuery.Selection.Add(userNameAttr);
            memberQuery.Find = new QueryFind("admin", new AttributeSelection("Username", memberType));
            QueryResult result = _services.Retrieve(memberQuery);
            foreach (var member in result.Assets)
            {
                var name = member.GetAttribute(userNameAttr).Value as string;
                Assert.IsFalse(string.IsNullOrEmpty(name));
                if (name != null) Assert.IsTrue(name.IndexOf("admin") > -1);
            }
        }
    }
}
