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
    
    文件名：Config.cs
    文件功能描述：全局设置
    
    
    创建标识：Senparc - 20150211
    
    修改标识：Senparc - 20150303
    修改描述：整理接口

    修改标识：Senparc - 20160813
    修改描述：v4.7.7 添加DefaultCacheNamespace

    修改标识：Senparc - 20171127
    修改描述：v4.18.5 添加Config.ApiMpHost属性，可以设置API域名

    修改标识：Senparc - 20180622
    修改描述：v5.0.2.1 修复 IsDebug 逻辑判断错误

    修改标识：Senparc - 20180717
    修改描述：v5.1.2 Config.SenparcWeixinSetting 提供默认实例

    修改标识：Senparc - 20190530
    修改描述：更新访问器表达式主题

    修改标识：Senparc - 20200918
    修改描述：v6.7.600 停用 file.api.weixin.qq.com 域名

    修改标识：Senparc - 20260910
    修改描述：增加 WorkUserAuthenticationApiPathPrefix，兼容企微 SaaS 与私有化用户身份接口路径差异

----------------------------------------------------------------*/

using System;
using Senparc.Weixin.Entities;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace Senparc.Weixin
{
    /// <summary>
    /// Senparc.Weixin 全局设置
    /// </summary>
    public static class Config
    {
        //private static bool _isDebug = false;

        /// <summary>
        /// <para>指定是否是Debug状态，如果是，系统会自动输出日志。</para>
        /// <para>如果 CO2NET.Config.IsDebug 为 true，则此参数也会为 true，否则以此参数为准。</para>
        /// </summary>
        public static bool IsDebug
        {
            get => CO2NET.Config.IsDebug || SenparcWeixinSetting.IsDebug;

            set => SenparcWeixinSetting.IsDebug = value;
        }

        /// <summary>
        /// 默认微信配置
        /// </summary>
        [Obsolete("请使用 SenparcWeixinSetting", true)]
        public static SenparcWeixinSetting DefaultSenparcWeixinSetting { get => SenparcWeixinSetting; set { SenparcWeixinSetting = value; } }

        /// <summary>
        /// <para>微信全局配置</para>
        /// <para>注意：在程序运行过程中修改 SenparcWeixinSetting.Items 中的微信配置值，并不能修改 Container 中的对应信息（如AppSecret），</para>
        /// <para>如果需要修改微信信息（如AppSecret）应该使用 xxContainer.Register() 修改，这里的值也会随之更新。</para>
        /// </summary>
        public static SenparcWeixinSetting SenparcWeixinSetting { get; set; }


        /// <summary>
        /// 微信支付使用沙箱模式（默认为false）
        /// </summary>
        public static bool UseSandBoxPay { get; set; }

        /// <summary>
        /// 请求超时设置（以毫秒为单位），默认为10秒。
        /// 说明：此处常量专为提供给方法的参数的默认值，不是方法内所有请求的默认超时时间。
        /// </summary>
        public const int TIME_OUT = CO2NET.Config.TIME_OUT;

        /// <summary>
        /// 网站根目录绝对路径
        /// </summary>
        [Obsolete("请使用 RootDirectoryPath", true)]
        public static string RootDictionaryPath
        {
            get => CO2NET.Config.RootDirectoryPath;
            set => CO2NET.Config.RootDirectoryPath = value;
        }

        /// <summary>
        /// 网站根目录绝对路径
        /// </summary>
        public static string RootDirectoryPath
        {
            get => CO2NET.Config.RootDirectoryPath;
            set => CO2NET.Config.RootDirectoryPath = value;
        }

        /// <summary>
        /// 默认缓存键的第一级命名空间，默认值：DefaultCache
        /// </summary>
        public static string DefaultCacheNamespace
        {
            get => CO2NET.Config.DefaultCacheNamespace;
            set => CO2NET.Config.DefaultCacheNamespace = value;
        }
        /// <summary>
        /// 当 JsonResult 不为“成功”状态时，是否抛出异常，默认为 true
        /// </summary>
        public static bool ThrownWhenJsonResultFaild { get; set; }

        #region API地址（前缀）设置

        #region  公众号（小程序）、开放平台 API 的服务器地址（默认为：https://api.weixin.qq.com）

        /// <summary>
        /// 公众号（小程序）、开放平台 API 的服务器地址（默认为：https://api.weixin.qq.com）
        /// </summary>
        public static string ApiMpHost { get; set; } = "https://api.weixin.qq.com";

        /// <summary>
        /// 公众号（小程序）、开放平台【文件下载】 API 的服务器地址（默认为：https://api.weixin.qq.com）
        /// <para>2020年9月15日停止使用http://file.api.weixin.qq.com域名：https://developers.weixin.qq.com/community/develop/doc/0002245dcdc8c06f36fa6a47d56400</para>
        /// </summary>
        public static string ApiMpFileHost { get; set; } = "https://api.weixin.qq.com";

        #endregion

        #region 企业微信 API 的服务器地址（默认为：https://qyapi.weixin.qq.com）

        /// <summary>
        /// 企业微信 API 的服务器地址（默认为：https://qyapi.weixin.qq.com）
        /// </summary>
        public static string ApiWorkHost { get; set; } = "https://qyapi.weixin.qq.com";

        private static string _workUserAuthenticationApiPathPrefix = "auth";

        /// <summary>
        /// 企业微信用户身份相关接口路径前缀（默认：auth，可设置为 user 以兼容部分私有化版本）。
        /// </summary>
        public static string WorkUserAuthenticationApiPathPrefix
        {
            get => _workUserAuthenticationApiPathPrefix;
            set => _workUserAuthenticationApiPathPrefix = string.IsNullOrWhiteSpace(value)
                ? "auth"
                : value.Trim('/');
        }

        #endregion

        #region 微信支付 API 的服务器地址（默认为：https://api.mch.weixin.qq.com）

        /// <summary>
        /// 微信支付 API 的服务器地址（默认为：https://api.mch.weixin.qq.com）
        /// </summary>
        public static string TenPayV3Host { get; set; } = "https://api.mch.weixin.qq.com";

        #endregion

        #region 微信服务商 API 的服务器地址（默认为：https://api.mch.weixin.qq.com）

        /// <summary>
        /// 微信服务商 API 的服务器地址（默认为：https://api.mch.weixin.qq.com）
        /// </summary>
        public static string TenPayV3Host { get; set; } = "https://api.mch.weixin.qq.com";

        #endregion

        #endregion

        /// <summary>
        /// 默认的AppId检查规则
        /// </summary>
        public static Func<string, PlatformType, bool> DefaultAppIdCheckFunc = (accessTokenOrAppId, platFormType) =>
        {
            if (platFormType == PlatformType.QY || platFormType == PlatformType.Work)
            {
                /*
                 * 企业号（企业微信）AppKey（Length=84）：wx7618c00000000222@044ZI5s6-ACxpAuOcm4md410pZ460pQUmxO9hIoMd09kRaJ1iSqhPfmg3-aBFF7q
                 * 企业号（企业微信）AccessToken（length=300）：MGelzm_P0N-41qH3PwHsNxp70rdVuB0SMEN7dE4E8eKpb0OpNQSp8jPUfgwIL_P9jcz-qGIOLbLEy3d8XQEJFfZtOLgTJqyg0rJbj6WyQJxdRVjbLnHr0-pg7oN9dD1NFI7-T7GLuJER3Pun-5cSiSmZgAegTDhXKZC8XfgjQAPPYLjZl7StBnO7dVcZStdyivZ92zq4PrDdNif9fa2p9lPSLqkur2PpDB9P7MsR8PDJWsKghEcmjB41OXohHGnqPWd5lUZaV1Y8p35BVz6PqjF-90UgAjI9IohVKVRClks
                 */

                //return accessTokenOrAppId != null && accessTokenOrAppId.Length < 256;

                /*
                 * 2017年9月26日开始，AccessToken长度有变化（长度有300、215、191等）
                 * AccessToken（Length=215）：_0evr6HbAnWCUfn1tRpbVY2uV63fDOfT-fUnpQcq6egl8bYFp3Xq45ebImXn5Aj1_nz_mFCUz9sDnoEkfy-jyXqJEc4Hty0BAo2VQTB8ogx7qkL2w1p0H2E1fKWwJrQ1285V0XhEQ0pcHMLwy9RbHuD4sHdAJ5ZkXGchNQ1eHsmseoBxucKvyAnEq9psJVLMjkU4G3ZRa0NoTBSy0g6ujg
                 */

                return accessTokenOrAppId != null && accessTokenOrAppId.Contains("@");
            }
            else
            {
                /*
                 * 公众号AppId：wxe273c3a02e09ff8c
                 * 公众号AccessToken：ga0wJ5ZmdB1Ef1gMMxmps6Uz1a9TXoutQtRqgYTbIqHfTm4Ssfoj0DjMLp1_KkG7FkaqS7m7f9rrYbqBQMBizRBQjHFG5ZIov8Wb0FBnHDq5fGpCu0S2H2j2aM8c6KDqGGEiAIAJJH
                 */
                return accessTokenOrAppId != null && accessTokenOrAppId.Length <= 32 /*wxc3c90837b0e76080*/
                ;
            }
        };

        static Config()
        {
            SenparcWeixinSetting = new SenparcWeixinSetting();//提供默认实例
            ThrownWhenJsonResultFaild = true;//默认接口返回不正确结果时抛出异常
        }
    }
}
