#region Apache License Version 2.0
/*----------------------------------------------------------------

Copyright 2026 Jeffrey Su & Suzhou Senparc Network Technology Co.,Ltd.

Licensed under the Apache License, Version 2.0 (the "License"); you may not use this file
except in compliance with the License. You may obtain a copy of the License at

http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software distributed under the
License is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND,
either express or implied. See the License for the specific language governing permissions
and limitations under the License.

Detail: https://github.com/JeffreySu/WeiXinMPSDK/blob/master/license.md

----------------------------------------------------------------*/
#endregion Apache License Version 2.0

/*----------------------------------------------------------------
    Copyright (C) 2026 Senparc
    
    文件名：TenPayHelper.cs
    文件功能描述：微信支付帮助类
    
    创建标识：Senparc - 20200222

    修改标识：Senparc - 20261205
    修改描述：支持按商户和应用区分支付配置，同时保留原商户证书键

----------------------------------------------------------------*/

using Senparc.Weixin.Entities;
using Senparc.Weixin.Exceptions;
using System.IO;
using System.Text.RegularExpressions;

namespace Senparc.Weixin.Helpers
{
    /// <summary>
    /// 微信支付帮助类
    /// </summary>
    public static class TenPayHelper
    {
        /// <summary>
        /// 获取商户级别的旧注册键及证书 HttpClient 名称。多个应用共用商户时不能用于区分支付配置。
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="subMchId"></param>
        /// <returns></returns>
        public static string GetRegisterKey(string mchId, string subMchId)
        {
            return mchId + "_" + subMchId;
        }

        /// <summary>
        /// 获取包含应用信息的支付配置注册键；没有应用信息时使用原商户键。
        /// </summary>
        /// <param name="mchId">商户号</param>
        /// <param name="subMchId">子商户号</param>
        /// <param name="appId">应用 AppId</param>
        /// <param name="subAppId">子商户应用 AppId</param>
        public static string GetRegisterKey(string mchId, string subMchId, string appId, string subAppId)
        {
            var merchantKey = GetRegisterKey(mchId, subMchId);
            return string.IsNullOrEmpty(appId) && string.IsNullOrEmpty(subAppId)
                ? merchantKey
                : merchantKey + "_" + appId + "_" + subAppId;
        }

        /// <summary>
        /// 获取微信支付（V3）配置注册键，包含商户及应用信息。
        /// </summary>
        /// <param name="senparcWeixinSettingForTenpayV3"></param>
        /// <returns></returns>
        public static string GetRegisterKey(ISenparcWeixinSettingForTenpayV3 senparcWeixinSettingForTenpayV3)
        {
            return GetRegisterKey(senparcWeixinSettingForTenpayV3.TenPayV3_MchId, senparcWeixinSettingForTenpayV3.TenPayV3_SubMchId,
                senparcWeixinSettingForTenpayV3.TenPayV3_AppId, senparcWeixinSettingForTenpayV3.TenPayV3_SubAppId);
        }

        /// <summary>
        /// 尝试从文件获取正确格式的私钥
        /// </summary>
        /// <returns></returns>
        public static string TryGetPrivateKeyFromFile(ref string tenPayV3_PrivateKey)
        {
            if (tenPayV3_PrivateKey != null && tenPayV3_PrivateKey.Length < 100 && tenPayV3_PrivateKey.StartsWith("~/"))
            {
                //虚拟路径
                //尝试读取文件
                var filePath = CO2NET.Utilities.ServerUtility.ContentRootMapPath(tenPayV3_PrivateKey);
                if (!File.Exists(filePath))
                {
                    Senparc.Weixin.WeixinTrace.BaseExceptionLog(new WeixinException("TenPayV3_PrivateKey 证书文件不存在！" + filePath));
                }

                var fileContent = File.ReadAllText(filePath);
                Regex regex = new Regex(@"(--([^\r\n])+--[\r\n]{0,1})|[\r\n]");
                var privateKey = regex.Replace(fileContent, "");
                tenPayV3_PrivateKey = privateKey;
            }
            return tenPayV3_PrivateKey;
        }

        /// <summary>
        /// 尝试从文件获取正确格式的私钥
        /// </summary>
        /// <returns></returns>
        public static string TryGetPublicKeyFromFile(ref string tenPayV3_PubKey)
        {
            if (tenPayV3_PubKey != null && tenPayV3_PubKey.Length < 100 && tenPayV3_PubKey.StartsWith("~/"))
            {
                //虚拟路径
                //尝试读取文件
                var filePath = CO2NET.Utilities.ServerUtility.ContentRootMapPath(tenPayV3_PubKey);
                if (!File.Exists(filePath))
                {
                    Senparc.Weixin.WeixinTrace.BaseExceptionLog(new WeixinException("TenPayV3_PubKey 证书文件不存在！" + filePath));
                }

                var fileContent = File.ReadAllText(filePath);
                Regex regex = new Regex(@"(--([^\r\n])+--[\r\n]{0,1})|[\r\n]");
                var publicKey = regex.Replace(fileContent, "");
                tenPayV3_PubKey = publicKey;
            }
            return tenPayV3_PubKey;
        }
    }
}
