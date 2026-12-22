/*----------------------------------------------------------------
    Copyright (C) 2026 Senparc
    
    文件名：ButtonGroup.cs
    文件功能描述：整个按钮设置（可以直接用ButtonGroup实例返回JSON对象）
    
    
    创建标识：Senparc - 20150313
    
    修改标识：Senparc - 20150313
    修改描述：整理接口

    修改标识：Senparc - 20261218
    修改描述：v3.33.1 兼容 System.Text.Json 菜单按钮多态序列化
----------------------------------------------------------------*/

using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Senparc.Weixin.Work.Entities.Menu
{
    /// <summary>
    /// 整个按钮设置（可以直接用ButtonGroup实例返回JSON对象）
    /// </summary>
    public class ButtonGroup
    {
        /// <summary>
        /// 按钮数组，按钮个数应为2~3个
        /// </summary>
        [JsonConverter(typeof(MenuButtonListJsonConverter<BaseButton>))]
        public List<BaseButton> button { get; set; }

        public ButtonGroup()
        {
            button = new List<BaseButton>();
        }
    }
}

