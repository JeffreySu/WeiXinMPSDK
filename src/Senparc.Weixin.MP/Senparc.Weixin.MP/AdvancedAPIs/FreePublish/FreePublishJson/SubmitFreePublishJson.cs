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
    
    文件名：SubmitFreePublishResultJson.cs
    文件功能描述：发布接口返回结果
    
    
    创建标识：dupeng0811 - 20220227

    修改标识：Copilot - 20261228
    修改描述：兼容微信将 publish_id 返回为 JSON 数字或字符串

----------------------------------------------------------------*/
using Senparc.Weixin.Entities;
using Senparc.Weixin.Helpers.Serializers;
using System.Text.Json.Serialization;

namespace Senparc.Weixin.MP.AdvancedAPIs.FreePublish.FreePublishJson
{
    /// <summary>
    /// 发布接口返回结果
    /// </summary>
    public class SubmitFreePublishResultJson : WxJsonResult
    {
        /// <summary>
        /// 发布任务 ID。
        /// 微信官方文档的返回参数表将此字段标记为 int，但官方返回示例又将其返回为字符串，
        /// 且 XML 示例值 2247503051 已超出 C# int 的取值范围，因此这里使用 string 保存。
        /// 当前转换器同时兼容 JSON 数字和字符串格式。
        /// 官方文档：https://developers.weixin.qq.com/doc/service/api/public/api_freepublish_submit.html
        /// </summary>
        [JsonConverter(typeof(JsonStringOrIntegerConverter))]
        public string publish_id { get; set; }
    }
}
