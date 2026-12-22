using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Senparc.CO2NET.Helpers;
using Senparc.CO2NET.Helpers.Serializers;
using Senparc.Weixin.CommonAPIs;
using Senparc.Weixin.MP.AdvancedAPIs.Card;
using Senparc.Weixin.MP.Entities.Menu;

namespace Senparc.Weixin.MP.Test.CommonAPIs
{
    [TestClass]
    [DoNotParallelize]
    public class MenuSerializationTests
    {
        private sealed class CustomButton : SingleButton
        {
            public string custom_value { get; set; }

            public CustomButton() : base("custom")
            {
            }
        }

        private static void AssertMenu(string json)
        {
            using (var document = JsonDocument.Parse(json))
            {
                var buttons = document.RootElement.GetProperty("button");
                Assert.AreEqual("click", buttons[0].GetProperty("type").GetString());
                Assert.AreEqual("key1", buttons[0].GetProperty("key").GetString());
                var children = buttons[1].GetProperty("sub_button");
                Assert.AreEqual("view", children[0].GetProperty("type").GetString());
                Assert.AreEqual("https://example.com/", children[0].GetProperty("url").GetString());
                Assert.AreEqual("custom", children[1].GetProperty("type").GetString());
                Assert.AreEqual("value", children[1].GetProperty("custom_value").GetString());
                Assert.AreEqual(JsonValueKind.Null, children[2].ValueKind);
            }
        }

        private static void AddButtons(ButtonGroupBase group)
        {
            group.button.Add(new SingleClickButton { name = "click", key = "key1" });
            var sub = new SubButton { name = "sub" };
            sub.sub_button.Add(new SingleViewButton { name = "view", url = "https://example.com/" });
            sub.sub_button.Add(new CustomButton { name = "custom", custom_value = "value" });
            sub.sub_button.Add(null);
            group.button.Add(sub);
        }

        [TestMethod]
        public void MenuSerializationPreservesRuntimeButtonFields()
        {
            var menu = new ButtonGroup();
            AddButtons(menu);
            var systemTextJson = SerializerHelper.GetJsonString(menu);
            AssertMenu(systemTextJson);
            AssertMenu(JsonConvert.SerializeObject(menu));

            var conditional = new ConditionalButtonGroup();
            AddButtons(conditional);
            AssertMenu(SerializerHelper.GetJsonString(conditional, new JsonSetting(false)));

            var builtInMenu = new ButtonGroup();
            builtInMenu.button.Add(new SingleClickButton { name = "click", key = "key1" });
            var builtInSubButton = new SubButton { name = "sub" };
            builtInSubButton.sub_button.Add(new SingleViewButton { name = "view", url = "https://example.com/" });
            builtInMenu.button.Add(builtInSubButton);
            var restored = SerializerHelper.GetObject<ButtonGroup>(SerializerHelper.GetJsonString(builtInMenu));
            Assert.IsInstanceOfType(restored.button[0], typeof(SingleClickButton));
            Assert.IsInstanceOfType(restored.button[1], typeof(SubButton));
            Assert.IsInstanceOfType(((SubButton)restored.button[1]).sub_button[0], typeof(SingleViewButton));
        }

        [TestMethod]
        public void MenuDeserializationTreatsEmptySubButtonsAsActions()
        {
            const string json = "{\"button\":[{\"type\":\"click\",\"name\":\"click\",\"key\":\"key1\",\"sub_button\":[]},{\"name\":\"sub\",\"sub_button\":[{\"type\":\"view\",\"name\":\"view\",\"url\":\"https://example.com/\",\"sub_button\":[]}]}]}";
            var restored = System.Text.Json.JsonSerializer.Deserialize<ButtonGroup>(json);

            Assert.AreEqual("key1", ((SingleClickButton)restored.button[0]).key);
            Assert.AreEqual("https://example.com/", ((SingleViewButton)((SubButton)restored.button[1]).sub_button[0]).url);
        }

        [TestMethod]
        public void CardCodeTypeUsesStringForSupportedSerializers()
        {
            var card = new Card_BaseInfoBase { code_type = Card_CodeType.CODE_TYPE_TEXT };
            StringAssert.Contains(System.Text.Json.JsonSerializer.Serialize(card), "\"code_type\":\"CODE_TYPE_TEXT\"");
#if !NET10_0_OR_GREATER
            StringAssert.Contains(JsonConvert.SerializeObject(card), "\"code_type\":\"CODE_TYPE_TEXT\"");
#endif
        }

        [TestMethod]
        public async Task ConfiguredSerializerIsUsedByBothPostPaths()
        {
            var previous = CommonJsonSend.SerializePostData;
            var setting = new JsonSetting(true);
            var menu = new ButtonGroup();
            AddButtons(menu);
            var calls = 0;
            try
            {
                CommonJsonSend.SerializePostData = (data, options) =>
                {
                    Assert.AreSame(menu, data);
                    Assert.AreSame(setting, options);
                    AssertMenu(JsonConvert.SerializeObject(data));
                    calls++;
                    throw new InvalidOperationException("serializer called");
                };

                Assert.ThrowsException<InvalidOperationException>(() =>
                    CommonJsonSend.Send(null, "https://example.com/", menu, jsonSetting: setting));
                await Assert.ThrowsExceptionAsync<InvalidOperationException>(() =>
                    CommonJsonSend.SendAsync(null, "https://example.com/", menu, jsonSetting: setting));
                Assert.AreEqual(2, calls);
                Assert.ThrowsException<ArgumentNullException>(() => CommonJsonSend.SerializePostData = null);
            }
            finally
            {
                CommonJsonSend.SerializePostData = previous;
            }
        }
    }
}
