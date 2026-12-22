/*----------------------------------------------------------------
    Copyright (C) 2026 Senparc
    
    文件名：SubButton.cs
    文件功能描述：子菜单按钮
    
    
    创建标识：Senparc - 20150313
    
    修改标识：Senparc - 20150313
    修改描述：整理接口

    修改标识：Senparc - 20261218
    修改描述：v3.33.1 兼容 System.Text.Json 子菜单按钮多态序列化
----------------------------------------------------------------*/

using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Senparc.Weixin.Work.Entities.Menu
{
    /// <summary>
    /// 子菜单
    /// </summary>
    public class SubButton : BaseButton, IBaseButton
    {
        /// <summary>
        /// 子按钮数组，按钮个数应为2~5个
        /// </summary>
        [JsonConverter(typeof(MenuButtonListJsonConverter<SingleButton>))]
        public List<SingleButton> sub_button { get; set; }

        public SubButton()
        {
            sub_button = new List<SingleButton>();
        }

        public SubButton(string name):this()
        {
            base.name = name;
        }
    }
}

