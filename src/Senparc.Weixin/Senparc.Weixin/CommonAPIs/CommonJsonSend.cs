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

    文件名：CommonJsonSend.cs
    文件功能描述：通过CommonJsonSend中的方法调用接口


    创建标识：Senparc - 20131031

    修改标识：Senparc - 20170606
    修改描述：v14.4.11 完善CommonJsonSend.SendAsync()方法参数

    修改标识：Senparc - 20190129
    修改描述：v6.3.8 修复 CommonJsonSend.Send() 方法中的异常请求结果自动抛出

    修改标识：Senparc - 20190602
    修改描述：v6.4.8 根据 Config.ThrownWhenJsonResultFaild 优化 getFailAction 和 postFailAction 抛出异常逻辑

    修改标识：Senparc - 20210413
    修改描述：v6.8.400 修复 CommonJsonSend.PostFailAction 公共请求失败处理抛错问题

    修改标识：Senparc - 20230110
    修改描述：v6.15.8 CommonJsonSend.Send() 方法提供 contentType 参数

    修改标识：Senparc - 20231026
    修改描述：v6.16.6 优化 postFailAction 中的异常记录

    修改标识：Senparc - 20260718
    修改描述：v6.24.0 移除 JSON 请求的额外 UTF-8 整体缓冲

    修改标识：Senparc - 20260726
    修改描述：v6.25.0 新增基于 JsonTypeInfo 的同步和异步微信 API 请求入口；增强微信 API 请求序列化、错误响应与 Native AOT 兼容能力

    修改标识：Senparc - 20261218
    修改描述：v6.26.1 支持初始化时配置普通 POST 请求的 JSON 序列化方法

----------------------------------------------------------------*/

using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using Senparc.CO2NET.Extensions;
using Senparc.CO2NET.Helpers;
using Senparc.CO2NET.Helpers.Serializers;
using Senparc.Weixin.Entities;
using Senparc.Weixin.Exceptions;
using Senparc.CO2NET.HttpUtility;
using Senparc.Weixin.Helpers.Serializers;

namespace Senparc.Weixin.CommonAPIs
{
    /// <summary>
    /// 所有高级接口共用的向微信服务器发送 API 请求的方法
    /// </summary>
    public static class CommonJsonSend
    {
        private static Func<object, JsonSetting, string> _serializePostData = SerializerHelper.GetJsonString;

        /// <summary>
        /// 普通 POST 请求的 JSON 序列化方法。请在应用启动时配置；默认使用 CO2NET 序列化。
        /// 不影响响应反序列化或使用 JsonTypeInfo 的重载。
        /// </summary>
        public static Func<object, JsonSetting, string> SerializePostData
        {
            get => _serializePostData;
            set => _serializePostData = value ?? throw new ArgumentNullException(nameof(value));
        }

        private static readonly HttpClient AotHttpClient = new HttpClient(new HttpClientHandler
        {
            UseCookies = false
        });

        #region 公共私有方法

        /// <summary>
        /// 设定条件，当API结果没有返回成功信息时抛出异常
        /// </summary>
        static Action<string, string> getFailAction = (apiUrl, returnText) =>
         {
             WeixinTrace.SendApiLog(apiUrl, returnText);

             if (returnText.Contains("errcode"))
             {
                 //可能发生错误
                 WxJsonResult errorResult = WeixinJsonSerializer.DeserializeWxJsonResult(returnText);

                 ErrorJsonResultException ex = null;
                 if (errorResult.errcode != ReturnCode.请求成功)
                 {
                     //发生错误，记录异常
                     ex = new ErrorJsonResultException(
                          string.Format("微信 GET 请求发生错误！错误代码：{0}，说明：{1}",
                                          (int)errorResult.errcode, errorResult.errmsg), null, errorResult, apiUrl);
                 }

                 if (Config.ThrownWhenJsonResultFaild && ex != null)
                 {
                     throw ex;//抛出异常
                 }
             }
         };

        /// <summary>
        /// 设定条件，当API结果没有返回成功信息时抛出异常
        /// </summary>
        static Action<string, string> postFailAction = (apiUrl, returnText) =>
        {
            if (returnText.Contains("errcode"))
            {
                //可能发生错误
                WxJsonResult errorResult = WeixinJsonSerializer.DeserializeWxJsonResult(returnText);
                ErrorJsonResultException ex = null;
                if (errorResult.errcode != ReturnCode.请求成功)
                {
                    var hints = errorResult.Hints is JsonElement hintsElement
                        ? hintsElement.GetRawText()
                        : errorResult.Hints?.ToString();
                    if (!string.IsNullOrWhiteSpace(hints))
                    {
                        hints = $"Hints：{hints}";
                    }

                    //发生错误，记录异常
                    ex = new ErrorJsonResultException(
                          string.Format("微信 POST 请求发生错误！错误代码：{0}；说明：{1}；{2}",
                                        (int)errorResult.errcode,
                                        errorResult.errmsg,
                                        hints),
                          null, errorResult, apiUrl);
                }

                if (Config.ThrownWhenJsonResultFaild && ex != null)
                {
                    throw ex;//抛出异常
                }
            }
        };

        #endregion

        #region 同步方法

        /// <summary>
        /// 向需要AccessToken的API发送消息的公共方法
        /// </summary>
        /// <param name="accessToken">这里的AccessToken是通用接口的AccessToken，非OAuth的。如果不需要，可以为null，此时urlFormat不要提供{0}参数</param>
        /// <param name="urlFormat"></param>
        /// <param name="data">如果是Get方式，可以为null</param>
        /// <param name="sendType"></param>
        /// <param name="timeOut">代理请求超时时间（毫秒）</param>
        /// <param name="checkValidationResult"></param>
        /// <param name="jsonSetting"></param>
        /// <param name="contentType">请求 Header 中的 Content-Type，输入 null 则自动设置</param>
        /// <returns></returns>
        public static WxJsonResult Send(string accessToken, string urlFormat, object data, CommonJsonSendType sendType = CommonJsonSendType.POST, int timeOut = CO2NET.Config.TIME_OUT, bool checkValidationResult = false, JsonSetting jsonSetting = null, string contentType = null)
        {
            return Send<WxJsonResult>(accessToken, urlFormat, data, sendType, timeOut, checkValidationResult, jsonSetting, contentType);
        }

        /// <summary>
        /// 向需要AccessToken的API发送消息的公共方法
        /// </summary>
        /// <param name="accessToken">这里的AccessToken是通用接口的AccessToken，非OAuth的。如果不需要，可以为null，此时urlFormat不要提供{0}参数</param>
        /// <param name="urlFormat">用accessToken参数填充{0}</param>
        /// <param name="data">如果是Get方式，可以为null</param>
        /// <param name="sendType"></param>
        /// <param name="timeOut">代理请求超时时间（毫秒）</param>
        /// <param name="checkValidationResult">验证服务器证书回调自动验证</param>
        /// <param name="jsonSetting"></param>
        /// <param name="contentType">请求 Header 中的 Content-Type，输入 null 则自动设置</param>
        /// <returns></returns>
        public static T Send<T>(string accessToken, string urlFormat, object data, CommonJsonSendType sendType = CommonJsonSendType.POST,
            int timeOut = CO2NET.Config.TIME_OUT, bool checkValidationResult = false, JsonSetting jsonSetting = null, string contentType = null)
        {
            //TODO:此方法可以设定一个日志记录开关

            try
            {
                var url = string.IsNullOrEmpty(accessToken) ? urlFormat : string.Format(urlFormat, accessToken.AsUrlData());
                switch (sendType)
                {
                    case CommonJsonSendType.GET:
                        return Get.GetJson<T>(CommonDI.CommonSP, url, afterReturnText: getFailAction);
                    case CommonJsonSendType.POST:
                        var jsonString = SerializePostData(data, jsonSetting);
                        using (MemoryStream ms = new MemoryStream())
                        {
                            using (var writer = new StreamWriter(ms, new UTF8Encoding(false), 1024, true))
                            {
                                writer.Write(jsonString);
                                writer.Flush();
                            }
                            ms.Seek(0, SeekOrigin.Begin);

                            WeixinTrace.SendApiPostDataLog(url, jsonString);//记录Post的Json数据

                            //PostGetJson方法中将使用WeixinTrace记录结果
                            return Post.PostGetJson<T>(CommonDI.CommonSP, url, null, ms,
                                timeOut: timeOut,
                                contentType: contentType,
                                afterReturnText: postFailAction,
                                checkValidationResult: checkValidationResult);
                        }

                    //TODO:对于特定的错误类型自动进行一次重试，如40001（目前的问题是同样40001会出现在不同的情况下面）
                    default:
                        throw new ArgumentOutOfRangeException("sendType");
                }
            }
            catch (ErrorJsonResultException ex)
            {
                ex.Url = urlFormat;
                throw;
            }
        }

        #endregion


        #region 异步方法

        /// <summary>
        /// 向需要AccessToken的API发送消息的公共方法
        /// </summary>
        /// <param name="accessToken">这里的AccessToken是通用接口的AccessToken，非OAuth的。如果不需要，可以为null，此时urlFormat不要提供{0}参数</param>
        /// <param name="urlFormat"></param>
        /// <param name="data">如果是Get方式，可以为null</param>
        /// <param name="sendType"></param>
        /// <param name="timeOut">代理请求超时时间（毫秒）</param>
        /// <param name="checkValidationResult">验证服务器证书回调自动验证</param>
        /// <param name="jsonSetting"></param>
        /// <param name="contentType">请求 Header 中的 Content-Type，输入 null 则自动设置</param>
        /// <returns></returns>
        public static async Task<WxJsonResult> SendAsync(string accessToken, string urlFormat, object data, CommonJsonSendType sendType = CommonJsonSendType.POST, int timeOut = CO2NET.Config.TIME_OUT, bool checkValidationResult = false, JsonSetting jsonSetting = null, string contentType = null)
        {
            return await SendAsync<WxJsonResult>(accessToken, urlFormat, data, sendType, timeOut, checkValidationResult, jsonSetting, contentType).ConfigureAwait(false);
        }

        /// <summary>
        /// 向需要AccessToken的API发送消息的公共方法
        /// </summary>
        /// <param name="accessToken">这里的AccessToken是通用接口的AccessToken，非OAuth的。如果不需要，可以为null，此时urlFormat不要提供{0}参数</param>
        /// <param name="urlFormat"></param>
        /// <param name="data">如果是Get方式，可以为null。在POST方式中将被转为JSON字符串提交</param>
        /// <param name="sendType">发送类型，POST或GET，默认为POST</param>
        /// <param name="timeOut">代理请求超时时间（毫秒）</param>
        /// <param name="checkValidationResult">验证服务器证书回调自动验证</param>
        /// <param name="jsonSetting">JSON字符串生成设置</param>
        /// <param name="contentType">请求 Header 中的 Content-Type，输入 null 则自动设置</param>
        /// <returns></returns>
        public static async Task<T> SendAsync<T>(string accessToken, string urlFormat, object data,
            CommonJsonSendType sendType = CommonJsonSendType.POST, int timeOut = CO2NET.Config.TIME_OUT,
            bool checkValidationResult = false, JsonSetting jsonSetting = null, string contentType = null)
        {
            try
            {
                var url = string.IsNullOrEmpty(accessToken) ? urlFormat : string.Format(urlFormat, accessToken.AsUrlData());

                switch (sendType)
                {
                    case CommonJsonSendType.GET:
                        return await Get.GetJsonAsync<T>(CommonDI.CommonSP, url, afterReturnText: getFailAction).ConfigureAwait(false);
                    case CommonJsonSendType.POST:
                        var jsonString = SerializePostData(data, jsonSetting);
                        using (MemoryStream ms = new MemoryStream())
                        {
                            using (var writer = new StreamWriter(ms, new UTF8Encoding(false), 1024, true))
                            {
                                await writer.WriteAsync(jsonString).ConfigureAwait(false);
                                await writer.FlushAsync().ConfigureAwait(false);
                            }
                            ms.Seek(0, SeekOrigin.Begin);

                            WeixinTrace.SendApiPostDataLog(url, jsonString);//记录Post的Json数据

                            //PostGetJson方法中将使用WeixinTrace记录结果
                            return await Post.PostGetJsonAsync<T>(CommonDI.CommonSP, url, null, ms,
                                timeOut: timeOut,
                                contentType: contentType,
                                afterReturnText: postFailAction,
                                checkValidationResult: checkValidationResult).ConfigureAwait(false);
                        }
                    default:
                        throw new ArgumentOutOfRangeException("sendType");
                }
            }
            catch (ErrorJsonResultException ex)
            {
                ex.Url = urlFormat;
                throw;
            }
        }

        #endregion

        #region Native AOT 兼容方法

        /// <summary>
        /// 使用 System.Text.Json 源生成元数据发送微信 API 请求。
        /// </summary>
        /// <typeparam name="TRequest">请求数据类型。</typeparam>
        /// <typeparam name="TResponse">响应数据类型。</typeparam>
        /// <param name="accessToken">AccessToken；不需要时可为 null。</param>
        /// <param name="urlFormat">API 地址。</param>
        /// <param name="data">POST 请求数据；GET 请求时可为默认值。</param>
        /// <param name="requestJsonTypeInfo">请求类型的源生成 JSON 元数据。</param>
        /// <param name="responseJsonTypeInfo">响应类型的源生成 JSON 元数据。</param>
        /// <param name="sendType">请求方法。</param>
        /// <param name="timeOut">超时时间（毫秒）。</param>
        /// <param name="contentType">Content-Type。</param>
        /// <param name="httpClient">可选的 HttpClient；需要代理、自定义证书校验等行为时由调用方配置并传入。</param>
        public static TResponse Send<TRequest, TResponse>(
            string accessToken,
            string urlFormat,
            TRequest data,
            JsonTypeInfo<TRequest> requestJsonTypeInfo,
            JsonTypeInfo<TResponse> responseJsonTypeInfo,
            CommonJsonSendType sendType = CommonJsonSendType.POST,
            int timeOut = CO2NET.Config.TIME_OUT,
            string contentType = null,
            HttpClient httpClient = null)
        {
            try
            {
                var url = string.IsNullOrEmpty(accessToken) ? urlFormat : string.Format(urlFormat, accessToken.AsUrlData());
                string returnText;

                switch (sendType)
                {
                    case CommonJsonSendType.GET:
                        using (var request = new HttpRequestMessage(HttpMethod.Get, url))
                        {
                            returnText = SendAotRequestAsync(request, timeOut, httpClient, CancellationToken.None)
                                .GetAwaiter()
                                .GetResult();
                        }
                        getFailAction(url, returnText);
                        break;
                    case CommonJsonSendType.POST:
                        var jsonString = WeixinJsonSerializer.Serialize(data, requestJsonTypeInfo);
                        using (var request = CreateAotPostRequest(url, jsonString, contentType))
                        {
                            WeixinTrace.SendApiPostDataLog(url, jsonString);
                            returnText = SendAotRequestAsync(request, timeOut, httpClient, CancellationToken.None)
                                .GetAwaiter()
                                .GetResult();
                        }

                        WeixinTrace.SendApiLog(url, returnText);
                        postFailAction(url, returnText);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(sendType));
                }

                return WeixinJsonSerializer.Deserialize(returnText, responseJsonTypeInfo);
            }
            catch (ErrorJsonResultException ex)
            {
                ex.Url = urlFormat;
                throw;
            }
        }

        /// <summary>
        /// 异步使用 System.Text.Json 源生成元数据发送微信 API 请求。
        /// </summary>
        public static async Task<TResponse> SendAsync<TRequest, TResponse>(
            string accessToken,
            string urlFormat,
            TRequest data,
            JsonTypeInfo<TRequest> requestJsonTypeInfo,
            JsonTypeInfo<TResponse> responseJsonTypeInfo,
            CommonJsonSendType sendType = CommonJsonSendType.POST,
            int timeOut = CO2NET.Config.TIME_OUT,
            string contentType = null,
            HttpClient httpClient = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var url = string.IsNullOrEmpty(accessToken) ? urlFormat : string.Format(urlFormat, accessToken.AsUrlData());
                string returnText;

                switch (sendType)
                {
                    case CommonJsonSendType.GET:
                        using (var request = new HttpRequestMessage(HttpMethod.Get, url))
                        {
                            returnText = await SendAotRequestAsync(request, timeOut, httpClient, cancellationToken).ConfigureAwait(false);
                        }
                        getFailAction(url, returnText);
                        break;
                    case CommonJsonSendType.POST:
                        var jsonString = WeixinJsonSerializer.Serialize(data, requestJsonTypeInfo);
                        using (var request = CreateAotPostRequest(url, jsonString, contentType))
                        {
                            WeixinTrace.SendApiPostDataLog(url, jsonString);
                            returnText = await SendAotRequestAsync(request, timeOut, httpClient, cancellationToken).ConfigureAwait(false);
                        }

                        WeixinTrace.SendApiLog(url, returnText);
                        postFailAction(url, returnText);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(sendType));
                }

                return WeixinJsonSerializer.Deserialize(returnText, responseJsonTypeInfo);
            }
            catch (ErrorJsonResultException ex)
            {
                ex.Url = urlFormat;
                throw;
            }
        }

        private static HttpRequestMessage CreateAotPostRequest(string url, string json, string contentType)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            var content = new StringContent(json, new UTF8Encoding(false));
            var contentTypeHeader = MediaTypeHeaderValue.Parse(
                string.IsNullOrWhiteSpace(contentType) ? "application/json" : contentType);
            if (string.IsNullOrWhiteSpace(contentTypeHeader.CharSet))
            {
                contentTypeHeader.CharSet = "utf-8";
            }

            content.Headers.ContentType = contentTypeHeader;
            request.Content = content;
            return request;
        }

        private static async Task<string> SendAotRequestAsync(
            HttpRequestMessage request,
            int timeOut,
            HttpClient httpClient,
            CancellationToken cancellationToken)
        {
            using (var timeoutTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                if (timeOut > 0)
                {
                    timeoutTokenSource.CancelAfter(timeOut);
                }

                var client = httpClient ?? AotHttpClient;
                using (var response = await client.SendAsync(request, timeoutTokenSource.Token).ConfigureAwait(false))
                {
                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                }
            }
        }

        #endregion
    }
}
