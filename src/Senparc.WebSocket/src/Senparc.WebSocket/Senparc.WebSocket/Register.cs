/*----------------------------------------------------------------
    Copyright (C) 2026 Senparc

    文件名：Register.cs
    文件功能描述：注册 Senparc.WebSocket 服务


    创建标识：Senparc - 20190712

    修改标识：Senparc - 20261206
    修改描述：v1.3.0 移除旧版 .NET Framework 支持并清理兼容代码，统一现代 .NET 目标框架
----------------------------------------------------------------*/

using Microsoft.Extensions.DependencyInjection;
using Senparc.CO2NET.RegisterServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Senparc.WebSocket
{
    public static class Register
    {
        /// <summary>
        /// 注册基于 SignalR 的 Senparc.WebSocket。注册过程中会执行 services.AddSignalR();
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddSenparcWebSocket<T>(this IServiceCollection services)
            where T : WebSocketMessageHandler, new()
        {
            services.AddSignalR();//使用 SignalR

            WebSocketConfig.RegisterMessageHandler<T>();//注册 WebSocket 消息处理程序
            return services;
        }
    }
}
