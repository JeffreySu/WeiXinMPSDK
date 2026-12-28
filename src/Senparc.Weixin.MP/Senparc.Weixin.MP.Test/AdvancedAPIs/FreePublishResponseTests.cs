using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Senparc.Weixin.MP.AdvancedAPIs.FreePublish.FreePublishJson;

namespace Senparc.Weixin.MP.Test.AdvancedAPIs;

[TestClass]
public class FreePublishResponseTests
{
    [DataTestMethod]
    [DataRow("{\"errcode\":0,\"publish_id\":\"2247503051\"}", "2247503051")]
    [DataRow("{\"errcode\":0,\"publish_id\":2247503051}", "2247503051")]
    [DataRow("{\"errcode\":0,\"publish_id\":9223372036854775807}", "9223372036854775807")]
    public void SubmitResultAcceptsStringOrIntegerPublishId(string json, string expected)
    {
        var result = JsonSerializer.Deserialize<SubmitFreePublishResultJson>(json);

        Assert.AreEqual(expected, result.publish_id);
    }

    [TestMethod]
    public void SubmitResultKeepsNullPublishIdAndRejectsNonIntegerNumbers()
    {
        var result = JsonSerializer.Deserialize<SubmitFreePublishResultJson>("{\"errcode\":0,\"publish_id\":null}");
        Assert.IsNull(result.publish_id);
        Assert.ThrowsException<JsonException>(() =>
            JsonSerializer.Deserialize<SubmitFreePublishResultJson>("{\"publish_id\":1.5}"));
    }
}
