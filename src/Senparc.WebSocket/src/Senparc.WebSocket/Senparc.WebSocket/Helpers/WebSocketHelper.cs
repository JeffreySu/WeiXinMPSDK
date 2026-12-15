/*----------------------------------------------------------------
    Copyright (C) 2026 Senparc

    文件名：WebSocketHelper.cs
    文件功能描述：WebSocket处理类


    创建标识：Senparc - 20170127

    修改标识：Senparc - 20170522
    修改描述：v0.7.0 修改 DateTime 为 DateTimeOffset

    修改标识：Senparc - 20261206
    修改描述：v1.3.0 移除旧版 .NET Framework 支持并清理兼容代码，统一现代 .NET 目标框架
----------------------------------------------------------------*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Senparc.WebSocket.SignalR;

namespace Senparc.WebSocket
{
    /// <summary>
    /// WebSocketHelper
    /// </summary>
    public class WebSocketHelper
    {
        public SenparcWebSocketHubBase WebSocket { get; set; }


        private readonly CancellationToken _cancellationToken;


        /// <summary>
        /// WebSocketHelper
        /// </summary>
        ///// <param name="webSocketContext"></param>
        /// <param name="cancellationToken"></param>
        public WebSocketHelper(SenparcWebSocketHubBase hub, CancellationToken cancellationToken)
        {

            WebSocket = hub;
            _cancellationToken = cancellationToken;
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="message">文字消息</param>
        /// <returns></returns>
        public async Task SendMessage(string message, IClientProxy clientProxy)
        {
            var data = new
            {
                content = message,
                time = DateTimeOffset.Now.DateTime.ToString()
            };

            var newString = Senparc.CO2NET.Helpers.SerializerHelper.GetJsonString(data);
            //String.Format("Hello, " + receiveString + " ! Time {0}", DateTimeOffset.Now.ToString());

            await WebSocket.SendAsync(newString, clientProxy, _cancellationToken).ConfigureAwait(false);
        }
    }
}

