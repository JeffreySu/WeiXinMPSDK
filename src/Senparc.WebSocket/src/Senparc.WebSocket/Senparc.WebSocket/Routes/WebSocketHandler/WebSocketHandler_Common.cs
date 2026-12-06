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
