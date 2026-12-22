using System.Collections.Generic;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Senparc.CO2NET.Helpers;
using Senparc.Weixin.Work.Entities;
using Senparc.Weixin.Work.Entities.Menu;
using Senparc.Weixin.Work.Entities.Request.KF;

namespace Senparc.Weixin.Work.Test.Serialization
{
    [TestClass]
    public class PolymorphicSerializationTests
    {
        [TestMethod]
        public void MenuSerializationPreservesConcreteButtonFields()
        {
            var group = new ButtonGroup();
            group.button.Add(new SingleClickButton { name = "click", key = "menu-key" });
            var subButton = new SubButton { name = "sub" };
            subButton.sub_button.Add(new SingleViewButton
            {
                name = "view",
                url = "https://example.com/"
            });
            group.button.Add(subButton);

            using (var document = JsonDocument.Parse(SerializerHelper.GetJsonString(group)))
            {
                var buttons = document.RootElement.GetProperty("button");
                Assert.AreEqual("menu-key", buttons[0].GetProperty("key").GetString());
                Assert.AreEqual("https://example.com/", buttons[1]
                    .GetProperty("sub_button")[0]
                    .GetProperty("url")
                    .GetString());
            }

            var restored = SerializerHelper.GetObject<ButtonGroup>(SerializerHelper.GetJsonString(group));
            Assert.IsInstanceOfType(restored.button[0], typeof(SingleClickButton));
            Assert.IsInstanceOfType(restored.button[1], typeof(SubButton));
            Assert.IsInstanceOfType(((SubButton)restored.button[1]).sub_button[0], typeof(SingleViewButton));
        }

        [TestMethod]
        public void RequestPackSerializationPreservesConcreteRequestFields()
        {
            var pack = new RequestPack
            {
                Items = new List<RequestBase>
                {
                    new RequestMessage
                    {
                        MsgId = 123,
                        Receiver = new Receiver { Type = "userid", Id = "user-1" }
                    },
                    new RequestEvent
                    {
                        Event = Senparc.Weixin.Work.Event.subscribe
                    }
                }
            };

            var json = SerializerHelper.GetJsonString(pack);
            var restored = SerializerHelper.GetObject<RequestPack>(json);

            Assert.AreEqual(123, ((RequestMessage)restored.Items[0]).MsgId);
            Assert.AreEqual("user-1", ((RequestMessage)restored.Items[0]).Receiver.Id);
            Assert.AreEqual(Senparc.Weixin.Work.Event.subscribe, ((RequestEvent)restored.Items[1]).Event);
        }
    }
}
