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

    文件名：MenuButtonListJsonConverter.cs
    文件功能描述：公众号菜单按钮列表的多态 JSON 转换器

    创建标识：Senparc - 20261222

    修改标识：Senparc - 20261222
    修改描述：v16.26.1 修复菜单按钮运行时类型序列化兼容性

    修改标识：Senparc - 20261222
    修改描述：v16.26.2 优先按操作类型恢复带空子菜单数组的按钮

----------------------------------------------------------------*/

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Senparc.Weixin.MP.Entities.Menu
{
    /// <summary>
    /// 按实际类型序列化菜单按钮，保留子类的类型和操作字段。
    /// </summary>
    public sealed class MenuButtonListJsonConverter<TButton> : JsonConverter<List<TButton>>
        where TButton : BaseButton
    {
        public override List<TButton> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (var document = JsonDocument.ParseValue(ref reader))
            {
                if (document.RootElement.ValueKind != JsonValueKind.Array)
                {
                    throw new JsonException($"Menu button collection must be an array, actual kind: {document.RootElement.ValueKind}.");
                }

                var result = new List<TButton>();
                foreach (var item in document.RootElement.EnumerateArray())
                {
                    if (item.ValueKind == JsonValueKind.Null)
                    {
                        result.Add(null);
                        continue;
                    }

                    var buttonType = ResolveButtonType(item);
                    result.Add(JsonSerializer.Deserialize(item.GetRawText(), buttonType, options) as TButton);
                }

                return result;
            }
        }

        public override void Write(Utf8JsonWriter writer, List<TButton> value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            foreach (var button in value)
            {
                if (button == null)
                {
                    writer.WriteNullValue();
                }
                else
                {
                    JsonSerializer.Serialize(writer, button, button.GetType(), options);
                }
            }
            writer.WriteEndArray();
        }

        private static Type ResolveButtonType(JsonElement item)
        {
            var type = TryGetProperty(item, "type", out var typeElement)
                ? typeElement.GetString()?.ToLowerInvariant()
                : null;

            switch (type)
            {
                case "click": return typeof(SingleClickButton);
                case "view": return typeof(SingleViewButton);
                case "location_select": return typeof(SingleLocationSelectButton);
                case "media_id": return typeof(SingleMediaIdButton);
                case "miniprogram": return typeof(SingleMiniProgramButton);
                case "pic_photo_or_album": return typeof(SinglePicPhotoOrAlbumButton);
                case "pic_sysphoto": return typeof(SinglePicSysphotoButton);
                case "pic_weixin": return typeof(SinglePicWeixinButton);
                case "scancode_push": return typeof(SingleScancodePushButton);
                case "scancode_waitmsg": return typeof(SingleScancodeWaitmsgButton);
                case "article_id": return typeof(SingleArticleIdButton);
                case "article_view_limited": return typeof(SingleArticleViewLimitedButton);
                case "view_limited": return typeof(SingleViewLimitedButton);
                default:
                    return string.IsNullOrEmpty(type) && TryGetProperty(item, "sub_button", out _)
                        ? typeof(SubButton) : typeof(TButton);
            }
        }

        private static bool TryGetProperty(JsonElement item, string name, out JsonElement value)
        {
            foreach (var property in item.EnumerateObject())
            {
                if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    value = property.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }
    }
}
