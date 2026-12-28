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

    文件名：JsonStringOrIntegerConverter.cs
    文件功能描述：兼容 JSON 字符串和整数值的 System.Text.Json 转换器

    创建标识：Copilot - 20261228

    修改标识：Copilot - 20261228
    修改描述：v6.26.2 统一微信接口字符串/整数 JSON 响应转换

----------------------------------------------------------------*/

using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Senparc.Weixin.Helpers.Serializers
{
    /// <summary>
    /// Reads integer identifiers or status values returned as either JSON strings or numbers.
    /// </summary>
    public sealed class JsonStringOrIntegerConverter : JsonConverter<string>
    {
        public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                return reader.GetString();
            }

            if (reader.TokenType == JsonTokenType.Number)
            {
                using (var document = JsonDocument.ParseValue(ref reader))
                {
                    var rawValue = document.RootElement.GetRawText();
                    if (long.TryParse(rawValue, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _))
                    {
                        return rawValue;
                    }
                }
            }

            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            throw new JsonException($"Expected a string or integer JSON value, but received {reader.TokenType}.");
        }

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(value);
            }
        }
    }
}
