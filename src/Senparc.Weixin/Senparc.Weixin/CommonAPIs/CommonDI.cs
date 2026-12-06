/*----------------------------------------------------------------
    Copyright (C) 2026 Senparc

    文件名：CommonDI.cs
    文件功能描述：CommonDI.cs 的微信相关功能实现


    创建标识：Senparc - 20200221

    修改标识：Senparc - 20261206
    修改描述：v6.26.0 移除旧版 .NET Framework 支持并清理兼容代码，统一现代 .NET 目标框架

----------------------------------------------------------------*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Senparc.Weixin
{
    /// <summary>
    /// 给 API 用的公共 DI 参数
    /// </summary>
    public class CommonDI
    {
        public static IServiceProvider _commonSP;
        public static IServiceProvider CommonSP
        {
            get
            {
                if (_commonSP == null)
                {
                    _commonSP = Senparc.CO2NET.SenparcDI.GetServiceProvider();
                }
                return _commonSP;
            }
            set
            {
                _commonSP = value;
            }
        }
    }
}
