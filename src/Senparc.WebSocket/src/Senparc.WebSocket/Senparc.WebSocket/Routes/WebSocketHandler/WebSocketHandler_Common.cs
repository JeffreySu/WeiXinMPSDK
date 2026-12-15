/*----------------------------------------------------------------
    Copyright (C) 2026 Senparc

    文件名：WebSocketHandler_Common.cs
    文件功能描述：WebSocketHandler_Common.cs 的微信相关功能实现


    创建标识：Senparc - 20170424

    修改标识：Senparc - 20261206
    修改描述：v1.3.0 移除旧版 .NET Framework 支持并清理兼容代码，统一现代 .NET 目标框架

----------------------------------------------------------------*/

using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Net.WebSockets;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Senparc.WebSocket.SignalR;

namespace Senparc.WebSocket
{
    public partial class WebSocketHandler
    {
        //.NET Core（SignalR）不需要

        //protected static async Task HandleMessage(SenparcWebSocketHubBase webSocket, string message)
        //{
        //    var cancellationToken = new CancellationToken();
        //    WebSocketHelper webSocketHandler = new WebSocketHelper(webSocket, /*webSocketContext, */cancellationToken);
        //    var receivedMessage = Newtonsoft.Json.JsonConvert.DeserializeObject<ReceivedMessage>(message);
        //    var messageHandler = WebSocketConfig.WebSocketMessageHandlerFunc.Invoke();
        //    //messageHandler.OnMessageReceiced(webSocketHandler,)
        //}




    }
}
