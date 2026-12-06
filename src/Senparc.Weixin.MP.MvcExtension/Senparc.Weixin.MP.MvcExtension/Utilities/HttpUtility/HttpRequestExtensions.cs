/*----------------------------------------------------------------
    Copyright (C) 2026 Senparc

    文件名：HttpRequestExtensions.cs
    文件功能描述：HttpRequestExtensions.cs 的微信相关功能实现


    创建标识：Senparc - 20170429

    修改标识：Senparc - 20261206
    修改描述：v7.18.0 移除旧版 .NET Framework 支持并清理兼容代码，统一现代 .NET 目标框架

----------------------------------------------------------------*/

using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.AspNetCore.Http
{
    public static class HttpRequestExtensions
    {

        public static string GetAbsoluteUri(this HttpRequest request)
        {
                 return new StringBuilder()
                .Append(request.Scheme)
                .Append("://")
                .Append(request.Host)
                .Append(request.PathBase)
                .Append(request.Path)
                .Append(request.QueryString)
                .ToString();
        }
    }
}
