using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Senparc.CO2NET;
using Senparc.Weixin.Entities;
using Senparc.Weixin.Exceptions;
using Senparc.Weixin.Helpers;
using Senparc.Weixin.TenPayV3.Helpers;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Senparc.Weixin.TenPayV3.Test
{
    [TestClass]
    public class MultiAccountRegistrationTests
    {
        [TestMethod]
        public void AutoRegisterItemsKeepsSameMerchantApplicationsSeparate()
        {
            const string json = """
                {
                  "SenparcWeixinSetting": {
                    "Items": {
                      "MiniA": { "TenPayV3_MchId": "test_multi_merchant", "TenPayV3_AppId": "wxA", "TenPayV3_APIv3Key": "keyA" },
                      "MiniB": { "TenPayV3_MchId": "test_multi_merchant", "TenPayV3_AppId": "wxB", "TenPayV3_APIv3Key": "keyB" },
                      "PartnerA": { "TenPayV3_MchId": "test_multi_merchant", "TenPayV3_SubMchId": "sub", "TenPayV3_AppId": "partner", "TenPayV3_SubAppId": "subA", "TenPayV3_APIv3Key": "keyC" },
                      "PartnerB": { "TenPayV3_MchId": "test_multi_merchant", "TenPayV3_SubMchId": "sub", "TenPayV3_AppId": "partner", "TenPayV3_SubAppId": "subB", "TenPayV3_APIv3Key": "keyD" }
                    }
                  }
                }
                """;
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
            var configuration = new ConfigurationBuilder().AddJsonStream(stream).Build();
            var setting = configuration.GetSection("SenparcWeixinSetting").Get<SenparcWeixinSetting>();
            using var rsaA = RSA.Create(2048);
            using var rsaB = RSA.Create(2048);
            setting.Items["MiniA"].TenPayV3_PrivateKey = Convert.ToBase64String(rsaA.ExportPkcs8PrivateKey());
            setting.Items["MiniB"].TenPayV3_PrivateKey = Convert.ToBase64String(rsaB.ExportPkcs8PrivateKey());
            setting.Items["MiniA"].EncryptionType = CertType.RSA;
            setting.Items["MiniB"].EncryptionType = CertType.RSA;

            var previousSetting = Config.SenparcWeixinSetting;
            BaseTenPayTest.RegisterServiceCollection();
            var environment = new Mock<IHostEnvironment>();
            environment.SetupGet(e => e.ContentRootPath).Returns(Directory.GetCurrentDirectory());
            var register = Senparc.CO2NET.AspNet.RegisterServices.RegisterService.Start(environment.Object, new SenparcSetting());
            using var services = new ServiceCollection().AddMemoryCache().BuildServiceProvider();
            try
            {
                Senparc.Weixin.All.WeixinEntensions.UseSenparcWeixin(register, setting, (r, s) => { }, true, services);

                var a = setting.Items["MiniA"];
                var b = setting.Items["MiniB"];
                var infoA = TenPayV3InfoCollection.Data[TenPayHelper.GetRegisterKey(a)];
                var infoB = TenPayV3InfoCollection.Data[TenPayHelper.GetRegisterKey(b)];
                Assert.AreEqual("wxA", infoA.AppId);
                Assert.AreEqual("wxB", infoB.AppId);
                Assert.AreEqual("keyA", infoA.TenPayV3_APIv3Key);
                Assert.AreEqual("keyB", infoB.TenPayV3_APIv3Key);
                Assert.AreSame(infoA, TenPayV3InfoCollection.GetForSetting(a));
                Assert.AreSame(infoB, TenPayV3InfoCollection.GetForSetting(b));
                Assert.AreSame(infoB, TenPayV3InfoCollection.Data[TenPayHelper.GetRegisterKey(a.TenPayV3_MchId, a.TenPayV3_SubMchId)]);
                Assert.AreEqual("wxA", Senparc.Weixin.TenPay.V3.TenPayV3InfoCollection.Data[TenPayHelper.GetRegisterKey(a)].AppId);
                Assert.AreEqual("wxB", Senparc.Weixin.TenPay.V3.TenPayV3InfoCollection.Data[TenPayHelper.GetRegisterKey(b)].AppId);
                Assert.AreEqual("subA", TenPayV3InfoCollection.GetForSetting(setting.Items["PartnerA"]).Sub_AppId);
                Assert.AreEqual("subB", TenPayV3InfoCollection.GetForSetting(setting.Items["PartnerB"]).Sub_AppId);

                var package = TenPaySignHelper.GetJsApiUiPackage("prepay", infoA, JsApiAppType.WxOpen);
                var message = $"{package.AppId}\n{package.Timestamp}\n{package.NonceStr}\n{package.PrepayIdPackage}\n";
                Assert.AreEqual("wxA", package.AppId);
                Assert.IsTrue(rsaA.VerifyData(Encoding.UTF8.GetBytes(message), Convert.FromBase64String(package.Signature), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
                Assert.IsFalse(rsaB.VerifyData(Encoding.UTF8.GetBytes(message), Convert.FromBase64String(package.Signature), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));

                var unknown = new SenparcWeixinSettingItem { TenPayV3_MchId = a.TenPayV3_MchId, TenPayV3_AppId = "unknown" };
                Assert.ThrowsException<WeixinException>(() => TenPayV3InfoCollection.GetForSetting(unknown));
            }
            finally
            {
                foreach (var name in new[] { "MiniA", "MiniB", "PartnerA", "PartnerB" })
                {
                    var item = setting.Items[name];
                    TenPayV3InfoCollection.Data.Remove(TenPayHelper.GetRegisterKey(item));
                    TenPayV3InfoCollection.Data.Remove(TenPayHelper.GetRegisterKey(item.TenPayV3_MchId, item.TenPayV3_SubMchId));
                    Senparc.Weixin.TenPay.V3.TenPayV3InfoCollection.Data.Remove(TenPayHelper.GetRegisterKey(item));
                    Senparc.Weixin.TenPay.V3.TenPayV3InfoCollection.Data.Remove(TenPayHelper.GetRegisterKey(item.TenPayV3_MchId, item.TenPayV3_SubMchId));
                }
                Config.SenparcWeixinSetting = previousSetting;
            }
        }

        [TestMethod]
        public void LegacyMerchantKeyStillWorksWithoutAppAndForManualRegistration()
        {
            var setting = new SenparcWeixinSettingItem { TenPayV3_MchId = "test_legacy_merchant" };
            var merchantKey = TenPayHelper.GetRegisterKey(setting.TenPayV3_MchId, null);
            Assert.AreEqual(merchantKey, TenPayHelper.GetRegisterKey(setting));
            var info = new TenPayV3Info(setting);
            try
            {
                TenPayV3InfoCollection.Data[merchantKey] = info;
                Assert.AreSame(info, TenPayV3InfoCollection.GetForSetting(setting));
                setting.TenPayV3_AppId = "wxManual";
                info.AppId = setting.TenPayV3_AppId;
                Assert.AreSame(info, TenPayV3InfoCollection.GetForSetting(setting));
            }
            finally
            {
                TenPayV3InfoCollection.Data.Remove(merchantKey);
            }
        }
    }
}
