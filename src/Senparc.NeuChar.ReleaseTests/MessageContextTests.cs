using Microsoft.VisualStudio.TestTools.UnitTesting;
using Senparc.NeuChar.Context;
using Senparc.NeuChar.Entities;
using System.Text.Json;
using System.Xml.Linq;

namespace Senparc.NeuChar.ReleaseTests;

[TestClass]
public class MessageContextTests
{
    [TestMethod]
    public void ContextRoundTripPreservesConcreteMessageProperties()
    {
        var context = new TestMessageContext { UserName = "user" };
        context.RequestMessages.Add(new TestRequest { Content = "request" });
        context.ResponseMessages.Add(new TestResponse { Content = "response" });

        var options = MessageContextJsonConverter<TestMessageContext, RequestMessageBase, ResponseMessageBase>
            .CreateSerializerOptions();
        var json = JsonSerializer.Serialize(context, options);
        var restored = MessageContextJsonConverter<TestMessageContext, RequestMessageBase, ResponseMessageBase>
            .Deserialize(json);

        Assert.AreEqual("user", restored.UserName);
        Assert.AreEqual("request", ((TestRequest)restored.RequestMessages[0]).Content);
        Assert.AreEqual("response", ((TestResponse)restored.ResponseMessages[0]).Content);
    }

    [TestMethod]
    public void ContextReadsLegacyNumericMessageTypes()
    {
        const string json = """
            {"UserName":"user","MaxRecordCount":10,
             "RequestMessages":[{"MsgType":0,"Content":"old request"}],
             "ResponseMessages":[{"MsgType":0,"Content":"old response"}]}
            """;

        var restored = MessageContextJsonConverter<TestMessageContext, RequestMessageBase, ResponseMessageBase>
            .Deserialize(json);

        Assert.AreEqual("old request", ((TestRequest)restored.RequestMessages[0]).Content);
        Assert.AreEqual("old response", ((TestResponse)restored.ResponseMessages[0]).Content);
    }
}

public class TestMessageContext : MessageContext<RequestMessageBase, ResponseMessageBase>
{
    public override RequestMessageBase GetRequestEntityMappingResult(RequestMsgType type, XDocument doc = null)
        => type == RequestMsgType.Text ? new TestRequest() : throw new System.NotSupportedException(type.ToString());

    public override ResponseMessageBase GetResponseEntityMappingResult(ResponseMsgType type, XDocument doc = null)
        => type == ResponseMsgType.Text ? new TestResponse() : throw new System.NotSupportedException(type.ToString());
}

public class TestRequest : RequestMessageBase
{
    public string Content { get; set; }
}

public class TestResponse : ResponseMessageBase
{
    public string Content { get; set; }
}
