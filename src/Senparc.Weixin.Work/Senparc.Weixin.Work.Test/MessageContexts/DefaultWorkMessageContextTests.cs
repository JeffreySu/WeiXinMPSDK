using Microsoft.VisualStudio.TestTools.UnitTesting;
using Senparc.NeuChar;
using Senparc.NeuChar.Context;
using Senparc.NeuChar.Entities;
using Senparc.Weixin.Work.Entities;
using Senparc.Weixin.Work.Entities.Request.Event;
using System.Text.Json;
using Senparc.Weixin.Work.MessageContexts;
using System.Xml.Linq;

namespace Senparc.Weixin.Work.Test.net6.ContextTests
{
    [TestClass]
    public class DefaultWorkMessageContextTests
    {
        [TestMethod]
        public void MissingEventNodeFallsBackToEventBase()
        {
            var result = new DefaultWorkMessageContext()
                .GetRequestEntityMappingResult(RequestMsgType.Event, new XDocument(new XElement("xml")));

            Assert.IsInstanceOfType(result, typeof(RequestMessageEventBase));
        }

        [TestMethod]
        public void DistributedContextRoundTripPreservesEventProperties()
        {
            var context = new DefaultWorkMessageContext { AppId = "corp-test", UserName = "user-1" };
            context.RequestMessages.Add(new RequestMessageEvent_Click
            {
                FromUserName = "user-1",
                ToUserName = "corp-test",
                EventKey = "menu-key"
            });

            var options = MessageContextJsonConverter<DefaultWorkMessageContext, IWorkRequestMessageBase, IWorkResponseMessageBase>
                .CreateSerializerOptions();
            var json = JsonSerializer.Serialize(context, context.GetType(), options);
            var restored = MessageContextJsonConverter<DefaultWorkMessageContext, IWorkRequestMessageBase, IWorkResponseMessageBase>
                .Deserialize(json);

            var restoredMessage = restored.RequestMessages[0] as RequestMessageEvent_Click;
            Assert.IsNotNull(restoredMessage);
            Assert.AreEqual("menu-key", restoredMessage.EventKey);
        }
    }
}
