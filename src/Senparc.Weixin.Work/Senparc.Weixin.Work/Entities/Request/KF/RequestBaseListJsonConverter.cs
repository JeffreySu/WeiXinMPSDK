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

    文件名：RequestBaseListJsonConverter.cs
    文件功能描述：企业微信客服请求消息列表的多态 JSON 转换器

    创建标识：Senparc - 20261222

    修改标识：Senparc - 20261222
    修改描述：v3.33.1 修复客服请求消息派生类型恢复兼容性

----------------------------------------------------------------*/

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Senparc.NeuChar;

namespace Senparc.Weixin.Work.Entities.Request.KF
{
    /// <summary>
    /// 按客服请求的运行时消息类型序列化 RequestBase 集合。
    /// </summary>
    public sealed class RequestBaseListJsonConverter : JsonConverter<List<RequestBase>>
    {
        public override List<RequestBase> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (var document = JsonDocument.ParseValue(ref reader))
            {
                var result = new List<RequestBase>();
                if (document.RootElement.ValueKind != JsonValueKind.Array)
                {
                    throw new JsonException($"RequestBase collection must be an array, actual kind: {document.RootElement.ValueKind}.");
                }

                foreach (var item in document.RootElement.EnumerateArray())
                {
                    if (item.ValueKind == JsonValueKind.Null)
                    {
                        result.Add(null);
                        continue;
                    }

                    var itemType = typeof(RequestBase);
                    if (item.TryGetProperty("Event", out _))
                    {
                        itemType = typeof(RequestEvent);
                    }
                    else if (item.TryGetProperty("MsgId", out _) ||
                             item.TryGetProperty("Receiver", out _))
                    {
                        itemType = typeof(RequestMessage);
                    }
                    else if (item.TryGetProperty("MsgType", out var msgType))
                    {
                        var requestMsgType = ReadMessageType(msgType, options);
                        if (requestMsgType == RequestMsgType.Event)
                        {
                            itemType = typeof(RequestEvent);
                        }
                        else if (requestMsgType != RequestMsgType.Unknown)
                        {
                            itemType = typeof(RequestMessage);
                        }
                    }

                    result.Add((RequestBase)JsonSerializer.Deserialize(item.GetRawText(), itemType, options));
                }

                return result;
            }
        }

        public override void Write(Utf8JsonWriter writer, List<RequestBase> value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            foreach (var item in value)
            {
                if (item == null)
                {
                    writer.WriteNullValue();
                }
                else
                {
                    JsonSerializer.Serialize(writer, item, item.GetType(), options);
                }
            }
            writer.WriteEndArray();
        }

        private static RequestMsgType ReadMessageType(JsonElement element, JsonSerializerOptions options)
        {
            if (element.ValueKind == JsonValueKind.String &&
                Enum.TryParse(element.GetString(), true, out RequestMsgType stringValue))
            {
                return stringValue;
            }

            return JsonSerializer.Deserialize<RequestMsgType>(element.GetRawText(), options);
        }
    }
}
