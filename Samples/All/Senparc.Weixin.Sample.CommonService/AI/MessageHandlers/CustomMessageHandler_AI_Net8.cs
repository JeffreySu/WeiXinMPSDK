#if NET8_0
using System.Threading.Tasks;
using Senparc.NeuChar.Entities;
using Senparc.Weixin.MP.Entities;
using Senparc.Weixin.MP.Entities.Request;
using Senparc.Weixin.MP.MessageHandlers;

namespace Senparc.Weixin.Sample.CommonService.CustomMessageHandler
{
    public partial class CustomMessageHandler
    {
        private Task<IResponseMessageBase> StartAIChatAsync()
        {
            var responseMessage = CreateResponseMessage<ResponseMessageText>();
            responseMessage.Content = "AI 对话功能需要 .NET 10 运行时。";
            return Task.FromResult<IResponseMessageBase>(responseMessage);
        }
        private Task<IResponseMessageBase> AIChatAsync(RequestMessageBase requestMessage)
        {
            return Task.FromResult<IResponseMessageBase>(null);
        }
    }
    #endif
}
