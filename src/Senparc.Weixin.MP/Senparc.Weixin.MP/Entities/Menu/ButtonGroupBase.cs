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
    
    文件名：ButtonGroup.cs
    文件功能描述：整个按钮设置（可以直接用ButtonGroup实例返回JSON对象）
    
    
    创建标识：Senparc - 20150211
    
    修改标识：Senparc - 20150303
    修改描述：整理接口

    修改标识：Senparc - 20261217
    修改描述：v16.26.1 序列化菜单按钮时保留实际类型字段
----------------------------------------------------------------*/

using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Senparc.Weixin.MP.Entities.Menu
{
    /// <summary>
    /// 整个按钮设置（可以直接用ButtonGroup实例返回JSON对象）
    /// </summary>
    public abstract class ButtonGroupBase : IButtonGroupBase
    {
        /// <summary>
        /// 按钮数组，按钮个数应为1-3个
        /// </summary>
        [JsonConverter(typeof(MenuButtonListJsonConverter<BaseButton>))]
        public List<BaseButton> button { get; set; }

        public ButtonGroupBase()
        {
            button = new List<BaseButton>();
        }
    }
}

