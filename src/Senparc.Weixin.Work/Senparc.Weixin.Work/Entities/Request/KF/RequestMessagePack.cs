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
    
    文件名：RequestPack.cs
    文件功能描述：客服请求消息
    
    
    创建标识：Senparc - 2017616

    修改标识：Senparc - 20180901
    修改描述：支持 NeuChar
    
    修改标识：Senparc - 20261024
    修改描述：兼容 System.Text.Json 枚举字符串并保持旧 JSON 契约

    修改标识：Senparc - 20261218
    修改描述：v3.33.1 保留客服请求消息集合中的具体消息字段

----------------------------------------------------------------*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Senparc.NeuChar.Entities;
using Senparc.Weixin.Entities;
using System.Text.Json.Serialization;

namespace Senparc.Weixin.Work.Entities.Request.KF
{
    public class RequestPack : IEntityBase
    {
        [System.Text.Json.Serialization.JsonConverter(typeof(Senparc.Weixin.Helpers.Serializers.JsonStringOrNumberEnumConverterFactory))]
        public AgentType AgentType { get; set; }
        public string ToUserName { get; set; }
        public int ItemCount { get; set; }
        [JsonConverter(typeof(RequestBaseListJsonConverter))]
        public List<RequestBase> Items { get; set; }
        public long PackageId { get; set; }
    }

    public enum AgentType
    {
        /// <summary>
        /// 内部客服
        /// </summary>
        kf_internal,
        /// <summary>
        /// 外部客服
        /// </summary>
        kf_external
    }
}

