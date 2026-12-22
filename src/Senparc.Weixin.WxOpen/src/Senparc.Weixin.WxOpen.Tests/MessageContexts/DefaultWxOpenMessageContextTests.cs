using Microsoft.VisualStudio.TestTools.UnitTesting;
using Senparc.NeuChar;
using Senparc.NeuChar.Context;
using Senparc.NeuChar.Entities;
using Senparc.Weixin.WxOpen.Entities;
using Senparc.Weixin.WxOpen.MessageContexts;
using System.Text.Json;
using System.Xml.Linq;

namespace Senparc.Weixin.WxOpen.Tests.MessageContexts
{
    [TestClass]
    public class DefaultWxOpenMessageContextTests
    {
        [TestMethod]
        public void MissingEventNodeFallsBackToEventBase()
        {
            var result = new DefaultWxOpenMessageContext()
                .GetRequestEntityMappingResult(RequestMsgType.Event, new XDocument(new XElement("xml")));

            Assert.IsInstanceOfType(result, typeof(RequestMessageEventBase));
        }

        [TestMethod]
        public void DistributedContextRoundTripPreservesEventProperties()
        {
            var context = new DefaultWxOpenMessageContext { AppId = "wx-test", UserName = "user-1" };
            context.RequestMessages.Add(new RequestMessageEvent_UserEnterTempSession
            {
                FromUserName = "user-1",
                ToUserName = "wx-test",
                SessionFrom = "session-from"
            });

            var options = MessageContextJsonConverter<DefaultWxOpenMessageContext, IRequestMessageBase, IResponseMessageBase>
                .CreateSerializerOptions();
            var json = JsonSerializer.Serialize(context, context.GetType(), options);
            var restored = MessageContextJsonConverter<DefaultWxOpenMessageContext, IRequestMessageBase, IResponseMessageBase>
                .Deserialize(json);

            var restoredMessage = restored.RequestMessages[0] as RequestMessageEvent_UserEnterTempSession;
            Assert.IsNotNull(restoredMessage);
            Assert.AreEqual("session-from", restoredMessage.SessionFrom);
        }
    }
}
