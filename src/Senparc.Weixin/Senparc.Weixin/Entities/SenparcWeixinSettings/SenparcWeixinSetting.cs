/*----------------------------------------------------------------
    Copyright (C) 2026 Senparc

    文件名：SenparcWeixinSetting.cs
    文件功能描述：Senparc.Weixin JSON 配置


    创建标识：Senparc - 20170302

    修改标识：Senparc - 20180622
    修改描述：v5.0.3.1 SenparcWeixinSetting 添加 Cache_Memcached_Configuration 属性

    修改标识：Senparc - 20180622
    修改描述：v5.0.6.2 WeixinRegister.UseSenparcWeixin() 方法去除 isDebug 参数，提供扩展缓存自动扫描添加功能

    修改标识：Senparc - 20180622
    修改描述：v5.0.8 SenparcWeixinSetting 构造函数提供 isDebug 参数

    修改标识：Senparc - 20180802
    修改描述：MP v15.2.0 SenparcWeixinSetting 添加 TenPayV3_WxOpenTenpayNotify 属性，用于设置小程序支付回调地址

    修改标识：Senparc - 20191002
    修改描述：v6.6.102 提供 SenparcWeixinSetting[key] 快捷索引器，对 Items 内容进行索引

    修改标识：Senparc - 20191004
    修改描述：添加 SenparcWeixinSetting.MpSetting 等一系列属性，用于快速筛选（限定）不同模块的指定参数

    修改标识：Senparc - 20261206
    修改描述：v6.26.0 移除旧版 .NET Framework 支持并清理兼容代码，统一现代 .NET 目标框架
----------------------------------------------------------------*/

using System;
using System.Collections.Generic;
using System.Text;

namespace Senparc.Weixin.Entities
{
    /// <summary>
    /// <para>Senparc.Weixin JSON 配置</para>
    /// </summary>
    public record class SenparcWeixinSetting : SenparcWeixinSettingItem//继承 SenparcWeixinSettingItem 是为了可以得到一组默认的参数，方便访问
    {
        #region 微信全局

        /// <summary>
        /// 是否处于 Debug 状态（仅限微信范围）
        /// </summary>
        public bool IsDebug { get; set; }

        #endregion

        /// <summary>
        /// 系统中所有微信设置的参数，默认已经添加一个 Key 为“Default”的对象
        /// </summary>
        public SenparcWeixinSettingItemCollection Items { get; set; }

        /// <summary>
        /// 从 Items 中获取对应键的参数
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public SenparcWeixinSettingItem this[string key]
        {
            get
            {
                return Items[key];
            }
            set
            {
                Items[key] = value;
            }
        }

        public ISenparcWeixinSettingForMP MpSetting => this;
        public ISenparcWeixinSettingForWxOpen WxOpenSetting => this;
        public ISenparcWeixinSettingForWork WorkSetting => this;
        public ISenparcWeixinSettingForOpen OpenSetting => this;
        public ISenparcWeixinSettingForOldTenpay OldTenpaySettting => this;
        public ISenparcWeixinSettingForTenpayV3 TenpayV3Setting => this;
        public ISenparcWeixinSettingForExtension ExtensionSetting => this;

        /// <summary>
        /// SenparcWeixinSetting 构造函数
        /// </summary>
        public SenparcWeixinSetting() : this(false)
        { }

        /// <summary>
        /// SenparcWeixinSetting 构造函数
        /// </summary>
        /// <param name="isDebug">是否开启 Debug 模式</param>
        /// <param name="isRoot">是否是根节点，如果是，将创建下级 Items 节点</param>
        public SenparcWeixinSetting(bool isDebug)
        {
            IsDebug = isDebug;

            Items = new SenparcWeixinSettingItemCollection();
            Items["Default"] = this;//储存第一个默认参数
        }


    }
}

