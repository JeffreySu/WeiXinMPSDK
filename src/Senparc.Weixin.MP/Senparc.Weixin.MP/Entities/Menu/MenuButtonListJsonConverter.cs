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

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Senparc.Weixin.MP.Entities.Menu
{
    /// <summary>
    /// 按实际类型序列化菜单按钮，保留子类的类型和操作字段。
    /// </summary>
    public sealed class MenuButtonListJsonConverter<TButton> : JsonConverter<List<TButton>> where TButton : BaseButton
    {
        public override List<TButton> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return JsonSerializer.Deserialize<List<TButton>>(ref reader, options);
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
    }
}
