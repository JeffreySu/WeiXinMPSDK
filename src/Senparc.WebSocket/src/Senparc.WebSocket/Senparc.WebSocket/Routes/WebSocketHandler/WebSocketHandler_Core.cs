/*----------------------------------------------------------------
    Copyright (C) 2026 Senparc

    文件名：WebSocketHandler_Core.cs
    文件功能描述：WebSocketHandler_Core.cs 的微信相关功能实现


    创建标识：Senparc - 20170425

    修改标识：Senparc - 20261206
    修改描述：v1.3.0 移除旧版 .NET Framework 支持并清理兼容代码，统一现代 .NET 目标框架

----------------------------------------------------------------*/

using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Net.WebSockets;
using System.Threading.Tasks;
using System.Threading;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Senparc.WebSocket.SignalR;


namespace Senparc.WebSocket
{


    //.NET Core(SignalR) 不需要

    //public partial class WebSocketHandler
    //{
    //    SenparcWebSocketHubBase _socket;

    //    WebSocketHandler(SenparcWebSocketHubBase socket)
    //    {
    //        this._socket = socket;
    //    }
    //}
}
