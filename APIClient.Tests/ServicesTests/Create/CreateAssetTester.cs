using System.Linq;
using HttpMock;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace VersionOne.SDK.APIClient.Tests.ServicesTests.Create
{
	using Asset = VersionOne.Assets.Asset;
	using IAsset = VersionOne.Assets.IAsset;

	[TestClass]
	public class CreateAssetTester
	{
		private const string AssetApiRoute = "/api/asset/";

		// The asset API answers a create whose Scope does not exist with 200 OK, nothing created and a command failure.
		private const string InvalidScopeResponse = @"{
  ""assetsCreated"": { ""oidTokens"": [], ""count"": 0 },
  ""assetsModified"": { ""oidTokens"": [], ""count"": 0 },
  ""assetsOperatedOn"": { ""oidTokens"": [], ""count"": 0 },
  ""commandFailures"": {
    ""commands"": [
      {
        ""@a1b2c3"": { ""AssetType"": ""Story"", ""Scope"": ""Scope:1015"", ""Name"": ""My Story"" },
        ""error"": { ""message"": ""Violation'Invalid'Story.Scope"", ""sourceCommandIndex"": 0 }
      }
    ],
    ""count"": 1
  },
  ""queryResult"": { ""results"": [], ""count"": -1 }
}";

		private const string PartialCreateResponse = @"{
  ""assetsCreated"": { ""oidTokens"": [ ""Epic:2001"" ], ""count"": 1 },
  ""assetsModified"": { ""oidTokens"": [], ""count"": 0 },
  ""assetsOperatedOn"": { ""oidTokens"": [], ""count"": 0 },
  ""commandFailures"": {
    ""commands"": [
      {
        ""@d4e5f6"": { ""AssetType"": ""Story"", ""Name"": ""My Story"", ""Estimate"": ""lots"", ""#ContextOid"": ""Epic:2001"" },
        ""error"": { ""message"": ""Violation'Invalid'Story.Estimate"", ""sourceCommandIndex"": 0 }
      }
    ],
    ""count"": 1
  },
  ""queryResult"": { ""results"": [], ""count"": -1 }
}";

		private const string CreatedResponse = @"{
  ""assetsCreated"": { ""oidTokens"": [ ""Story:1585"" ], ""count"": 1 },
  ""assetsModified"": { ""oidTokens"": [], ""count"": 0 },
  ""assetsOperatedOn"": { ""oidTokens"": [], ""count"": 0 },
  ""commandFailures"": { ""commands"": [], ""count"": 0 },
  ""queryResult"": { ""results"": [], ""count"": -1 }
}";

		private static IAsset CreateViaConnector(string baseUrl, IAsset asset) =>
			V1Connector.WithInstanceUrl(baseUrl)
				.WithUserAgentHeader("CreateAssetTester", "0.0")
				.WithUsernameAndPassword("admin", "admin")
				.Create(asset);

		private static string StubAssetApi(int port, string response)
		{
			var baseUrl = $"http://localhost:{port}";
			HttpMockRepository.At(baseUrl).Stub(s => s.Post(AssetApiRoute)).Return(response).OK();
			return baseUrl;
		}

		private static Asset NewStory()
		{
			dynamic story = new Asset("Story");
			story.Scope = "Scope:1015";
			story.Name = "My Story";
			return story;
		}

		[TestMethod]
		public void Create_throws_the_API_failure_message_when_nothing_is_created()
		{
			var baseUrl = StubAssetApi(9201, InvalidScopeResponse);

			var exception = Assert.ThrowsExactly<AssetCreationException>(() => CreateViaConnector(baseUrl, NewStory()));

			StringAssert.Contains(exception.Message, "Violation'Invalid'Story.Scope");
			StringAssert.Contains(exception.Message, "created 0 of 1");
			CollectionAssert.AreEqual(new[] { "Violation'Invalid'Story.Scope" }, exception.FailureMessages.ToArray());
			Assert.AreEqual(1, exception.RequestedCount);
			Assert.AreEqual(0, exception.CreatedOidTokens.Count);
			Assert.AreEqual(1, (int)exception.CommandFailures["count"]);
		}

		[TestMethod]
		public void Create_throws_when_fewer_assets_are_created_than_the_payload_contains()
		{
			var baseUrl = StubAssetApi(9202, PartialCreateResponse);
			var epic = new Asset("Epic", new
			{
				Scope = "Scope:0",
				Name = "My Epic",
				Subs = new[] { new { AssetType = "Story", Name = "My Story", Estimate = "lots" } }
			});

			var exception = Assert.ThrowsExactly<AssetCreationException>(() => CreateViaConnector(baseUrl, epic));

			StringAssert.Contains(exception.Message, "created 1 of 2");
			StringAssert.Contains(exception.Message, "Violation'Invalid'Story.Estimate");
			CollectionAssert.AreEqual(new[] { "Epic:2001" }, exception.CreatedOidTokens.ToArray());
			Assert.AreEqual(2, exception.RequestedCount);
		}

		[TestMethod]
		public void Create_applies_the_created_oid_when_the_asset_is_created()
		{
			var baseUrl = StubAssetApi(9203, CreatedResponse);

			var created = CreateViaConnector(baseUrl, NewStory());

			Assert.AreEqual("Story:1585", created.Oid);
		}
	}
}
