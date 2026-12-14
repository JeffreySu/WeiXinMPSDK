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

    文件名：TenPayV3InfoCollection.cs
    文件功能描述：微信支付V3信息集合，Key为商户号（MchId）


    创建标识：Senparc - 20140810

    修改标识：Senparc - 20150303
    修改描述：整理接口

    修改标识：Senparc - 20180707
    修改描述：TenPayV3InfoCollection 的 Register() 的微信参数自动添加到 Config.SenparcWeixinSetting.Items 下

    修改标识：Senparc - 20180802
    修改描述：v15.2.0 SenparcWeixinSetting 添加 TenPayV3_WxOpenTenpayNotify 属性，用于设置小程序支付回调地址

    修改标识：Senparc - 20190521
    修改描述：v1.4.0 .NET Core 添加多证书注册功能

    TODO：升级为Container

    修改标识：Senparc - 20260718
    修改描述：v2.4.1 为商户配置集合增加线程安全访问

    修改标识：Senparc - 20260718
    修改描述：v2.5.0 保持商户配置集合线程安全并适配公钥刷新

    修改标识：Senparc - 20261205
    修改描述：按商户和应用注册支付配置，保留原商户键兼容旧调用

----------------------------------------------------------------*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
#if NETSTANDARD2_0 || NETSTANDARD2_1
using Microsoft.Extensions.DependencyInjection;
#endif
using Senparc.CO2NET.Extensions;
using Senparc.Weixin.Entities;
using Senparc.Weixin.Exceptions;
using Senparc.Weixin.Helpers;

namespace Senparc.Weixin.TenPayV3
{
    /// <summary>
    /// 微信支付信息集合，Key为商户号（MchId）
    /// </summary>
    public class TenPayV3InfoCollection : Dictionary<string, TenPayV3Info>
    {
        private readonly object _syncRoot = new object();

        /// <summary>
        /// 微信支付信息集合，Key为商户号（MchId）
        /// </summary>
        public static TenPayV3InfoCollection Data = new TenPayV3InfoCollection();

        /// <summary>
        /// 注册TenPayV3Info信息
        /// </summary>
        /// <param name="tenPayV3Info"></param>
        /// <param name="name">公众号唯一标识（或名称）</param>
        public static void Register(TenPayV3Info tenPayV3Info, string name)
        {
            var merchantKey = TenPayHelper.GetRegisterKey(tenPayV3Info.MchId, tenPayV3Info.Sub_MchId);
            var key = TenPayHelper.GetRegisterKey(tenPayV3Info.MchId, tenPayV3Info.Sub_MchId, tenPayV3Info.AppId, tenPayV3Info.Sub_AppId);
            lock (Data._syncRoot)
            {
                Data[merchantKey] = tenPayV3Info;
                Data[key] = tenPayV3Info;
            }

            //添加到全局变量
            if (!name.IsNullOrEmpty())
            {
                Senparc.Weixin.Config.SenparcWeixinSetting.Items[name].TenPayV3_AppId = tenPayV3Info.AppId;
                Senparc.Weixin.Config.SenparcWeixinSetting.Items[name].TenPayV3_AppSecret = tenPayV3Info.AppSecret;
                Senparc.Weixin.Config.SenparcWeixinSetting.Items[name].TenPayV3_MchId = tenPayV3Info.MchId;
                Senparc.Weixin.Config.SenparcWeixinSetting.Items[name].TenPayV3_Key = tenPayV3Info.Key;
                Senparc.Weixin.Config.SenparcWeixinSetting.Items[name].TenPayV3_CertPath = tenPayV3Info.CertPath;
                Senparc.Weixin.Config.SenparcWeixinSetting.Items[name].TenPayV3_CertSecret = tenPayV3Info.CertSecret;
                Senparc.Weixin.Config.SenparcWeixinSetting.Items[name].TenPayV3_TenpayNotify = tenPayV3Info.TenPayV3Notify;
                Senparc.Weixin.Config.SenparcWeixinSetting.Items[name].TenPayV3_WxOpenTenpayNotify = tenPayV3Info.TenPayV3_WxOpenNotify;
                Senparc.Weixin.Config.SenparcWeixinSetting.Items[name].TenPayV3_SubMchId = tenPayV3Info.Sub_MchId;
                Senparc.Weixin.Config.SenparcWeixinSetting.Items[name].TenPayV3_SubAppId = tenPayV3Info.Sub_AppId;
                Senparc.Weixin.Config.SenparcWeixinSetting.Items[name].TenPayV3_SubAppSecret = tenPayV3Info.Sub_AppSecret;
            }
        }

        /// <summary>
        /// 获取 APIv3 的公钥
        /// </summary>
        /// <param name="senparcWeixinSettingForTenpayV3"></param>
        /// <param name="tenpaySerialNumber"></param>
        /// <returns></returns>
        public static Task<string> GetAPIv3PublicKeyAsync(ISenparcWeixinSettingForTenpayV3 senparcWeixinSettingForTenpayV3, string tenpaySerialNumber)
        {
            return GetAPIv3PublicKeyAsync(senparcWeixinSettingForTenpayV3, tenpaySerialNumber, CancellationToken.None);
        }

        public static async Task<string> GetAPIv3PublicKeyAsync(ISenparcWeixinSettingForTenpayV3 senparcWeixinSettingForTenpayV3, string tenpaySerialNumber, CancellationToken cancellationToken)
        {
            var tenpayV3Info = GetForSetting(senparcWeixinSettingForTenpayV3);
            var pubKey = await tenpayV3Info.GetPublicKeyAsync(tenpaySerialNumber, senparcWeixinSettingForTenpayV3, cancellationToken).ConfigureAwait(false);
            return pubKey;
        }

        /// <summary>
        /// 按支付配置获取已注册的商户及应用信息。
        /// </summary>
        public static TenPayV3Info GetForSetting(ISenparcWeixinSettingForTenpayV3 setting)
        {
            var key = TenPayHelper.GetRegisterKey(setting);
            lock (Data._syncRoot)
            {
                if (Data.TryGetValue(key, out var info))
                {
                    return info;
                }

                var merchantKey = TenPayHelper.GetRegisterKey(setting.TenPayV3_MchId, setting.TenPayV3_SubMchId);
                if (Data.TryGetValue(merchantKey, out info)
                    && string.Equals(info.AppId ?? "", setting.TenPayV3_AppId ?? "", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(info.Sub_AppId ?? "", setting.TenPayV3_SubAppId ?? "", StringComparison.OrdinalIgnoreCase))
                {
                    return info;
                }
            }

            throw new WeixinException(string.Format("TenPayV3InfoCollection尚未注册Mch及App：{0}", key));
        }

        /// <summary>
        /// 索引 TenPayV3Info
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public new TenPayV3Info this[string key]
        {
            get
            {
                lock (_syncRoot)
                {
                    if (!base.TryGetValue(key, out var value))
                    {
                        throw new WeixinException(string.Format("TenPayV3InfoCollection尚未注册Mch：{0}", key));
                    }

                    return value;
                }
            }
            set
            {
                lock (_syncRoot)
                {
                    base[key] = value;
                }
            }
        }

        /// <summary>
        /// 获取当前注册数量。
        /// </summary>
        public new int Count
        {
            get
            {
                lock (_syncRoot)
                {
                    return base.Count;
                }
            }
        }

        public new void Add(string key, TenPayV3Info value)
        {
            lock (_syncRoot)
            {
                base.Add(key, value);
            }
        }

        public new bool Remove(string key)
        {
            lock (_syncRoot)
            {
                return base.Remove(key);
            }
        }

        public new bool ContainsKey(string key)
        {
            lock (_syncRoot)
            {
                return base.ContainsKey(key);
            }
        }

        public new bool TryGetValue(string key, out TenPayV3Info value)
        {
            lock (_syncRoot)
            {
                return base.TryGetValue(key, out value);
            }
        }

        public new void Clear()
        {
            lock (_syncRoot)
            {
                base.Clear();
            }
        }

        /// <summary>
        /// TenPayV3InfoCollection 构造函数
        /// </summary>
        public TenPayV3InfoCollection() : base(StringComparer.OrdinalIgnoreCase)
        {

        }

       
    }
}
