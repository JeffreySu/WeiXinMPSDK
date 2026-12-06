/*----------------------------------------------------------------
    Copyright (C) 2026 Senparc

    文件名：UnionIdToExternalUserIdResult.cs
    文件功能描述：UnionIdToExternalUserIdResult.cs 的微信相关功能实现


    创建标识：Senparc - 20230224

    修改标识：Senparc - 20261206
    修改描述：v3.33.0 移除旧版 .NET Framework 支持并清理兼容代码，统一现代 .NET 目标框架

----------------------------------------------------------------*/

﻿using Senparc.Weixin.Entities;

using System.Collections.Generic;

namespace Senparc.Weixin.Work.AdvancedAPIs.Corpgroup.Base
{
    /// <summary>
    /// 通过unionid和openid查询external_userid 响应参数
    /// </summary>
    public class UnionIdToExternalUserIdResult : WorkJsonResult
    {
        /// <summary>
        /// 该unionid对应的外部联系人信息
        /// </summary>
        public List<UnionIdToExternalUserIdResult_ExternalUserIdInfo> external_userid_info { get; set; }
    }

    public class UnionIdToExternalUserIdResult_ExternalUserIdInfo
    {
        /// <summary>
        /// 所属企业id
        /// </summary>
        public string corpid { get; set; }

        /// <summary>
        /// 外部联系人id
        /// </summary>
        public string external_userid { get; set; }
    }
}
