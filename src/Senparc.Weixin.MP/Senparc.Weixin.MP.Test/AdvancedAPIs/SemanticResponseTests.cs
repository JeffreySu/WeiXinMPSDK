using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Senparc.Weixin.MP.AdvancedAPIs.Semantic;

namespace Senparc.Weixin.MP.Test.AdvancedAPIs;

[TestClass]
public class SemanticResponseTests
{
    [DataTestMethod]
    [DataRow("{\"ret\":0}", "0")]
    [DataRow("{\"ret\":1}", "1")]
    [DataRow("{\"ret\":\"0\"}", "0")]
    public void SemanticResultAcceptsNumericOrStringRet(string json, string expected)
    {
        var result = JsonSerializer.Deserialize<BaseSemanticResultJson>(json);

        Assert.AreEqual(expected, result.ret);
    }

    [TestMethod]
    public void SemanticResultRejectsNonIntegerRetValues()
    {
        Assert.ThrowsException<JsonException>(() =>
            JsonSerializer.Deserialize<BaseSemanticResultJson>("{\"ret\":0.5}"));
    }
}
