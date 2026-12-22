using System.Collections.Generic;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Senparc.CO2NET.Helpers;
using Senparc.NeuChar;
using Senparc.Weixin.Work.Entities.Menu;
using Senparc.Weixin.Work.Entities.Request.KF;
using Receiver = Senparc.Weixin.Work.Entities.Receiver;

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
        public void MenuDeserializationTreatsEmptySubButtonsAsActions()
        {
            const string json = "{\"button\":[{\"type\":\"click\",\"name\":\"click\",\"key\":\"key1\",\"sub_button\":[]},{\"name\":\"sub\",\"sub_button\":[{\"type\":\"view\",\"name\":\"view\",\"url\":\"https://example.com/\",\"sub_button\":[]}]}]}";
            var restored = JsonSerializer.Deserialize<ButtonGroup>(json);

            Assert.AreEqual("key1", ((SingleClickButton)restored.button[0]).key);
            Assert.AreEqual("https://example.com/", ((SingleViewButton)((SubButton)restored.button[1]).sub_button[0]).url);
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

        [TestMethod]
        public void RequestPackRoundTripsConcreteMessagesWithNamingOptions()
        {
            var pack = new RequestPack
            {
                Items = new List<RequestBase>
                {
                    new RequestMessageText { MsgId = 1, Content = "hello" },
                    new RequestMessageImage { MsgId = 2, MediaId = "media", PicUrl = "https://example.com/image" },
                    new RequestMessageVoice { MediaId = "voice" },
                    new RequestMessageFile { MediaId = "file" },
                    new RequestMessageLink { Title = "link" },
                    new RequestMessageLocation { Label = "location" },
                    new RequestEvent { Event = Senparc.Weixin.Work.Event.subscribe }
                }
            };

            foreach (var options in new[]
            {
                new JsonSerializerOptions(),
                new JsonSerializerOptions(JsonSerializerDefaults.Web),
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower }
            })
            {
                var json = JsonSerializer.Serialize(pack, options);
                if (options.PropertyNameCaseInsensitive)
                {
                    json = json.Replace("\"msgType\"", "\"MSGTYPE\"").Replace("\"event\"", "\"EVENT\"");
                }
                var restored = JsonSerializer.Deserialize<RequestPack>(json, options);

                Assert.AreEqual("hello", ((RequestMessageText)restored.Items[0]).Content);
                Assert.AreEqual(RequestMsgType.Text, restored.Items[0].MsgType);
                var image = (RequestMessageImage)restored.Items[1];
                Assert.AreEqual("media", image.MediaId);
                Assert.AreEqual("https://example.com/image", image.PicUrl);
                Assert.AreEqual(RequestMsgType.Image, image.MsgType);
                Assert.AreEqual("voice", ((RequestMessageVoice)restored.Items[2]).MediaId);
                Assert.AreEqual("file", ((RequestMessageFile)restored.Items[3]).MediaId);
                Assert.AreEqual("link", ((RequestMessageLink)restored.Items[4]).Title);
                Assert.AreEqual("location", ((RequestMessageLocation)restored.Items[5]).Label);
                Assert.AreEqual(Senparc.Weixin.Work.Event.subscribe, ((RequestEvent)restored.Items[6]).Event);
            }
        }

        [TestMethod]
        public void RequestPackUsesCaseInsensitiveFallbackDiscriminators()
        {
            const string json = "{\"items\":[{\"MSGID\":123},{\"RECEIVER\":{\"id\":\"user-1\"}},{\"EVENT\":1}]}";
            var restored = JsonSerializer.Deserialize<RequestPack>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web));

            Assert.AreEqual(123, ((RequestMessage)restored.Items[0]).MsgId);
            Assert.AreEqual("user-1", ((RequestMessage)restored.Items[1]).Receiver.Id);
            Assert.IsInstanceOfType(restored.Items[2], typeof(RequestEvent));
        }
    }
}
