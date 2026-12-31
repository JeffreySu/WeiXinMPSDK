# Senparc.Weixin.WxOpen Sample

当前 Sample 用于独立演示微信小程序的主要功能

打开 `Senparc.Weixin.Sample.WxOpen.sln` 打开解决方案（使用 Nuget 包引用）。

文件夹   |     说明
--------|------------
Senparc.Weixin.Sample.WxOpen | 微信小程序服务器代码端示例 + 说明文档，保留登录、消息等基础能力
Senparc.Weixin.WxOpen.AppDemo | 微信小程序客户端代码示例，默认对接线上 net10 Sample：https://sdk.weixin.senparc.com

## 小程序支付 Demo 后端

小程序支付 Demo 的统一后端位于全量 Sample：

- 代码：`Samples/All/net10-mvc/Senparc.Weixin.Sample.Net10`
- 说明页：https://sdk.weixin.senparc.com/WxOpenPay/Index
- 回调地址：https://sdk.weixin.senparc.com/WxOpenPay/PayNotifyUrl

独立 WxOpen Sample 中如仍保留支付示例代码，仅用于本地对照，线上联调以 net10 Sample 为准。

## 打开全量 Sample 项目

当前您仍然可以使用 [全量 Sample](../All/net6-mvc/) 解决方案打开，并将 Senparc.Weixin.Sample.MP 项目设为启动项目。

## 引用源码调试

当前项目默认使用 Nuget 包引用，如果您想直接引用源码调试，可以打开 [全量 Sample](../All/net6-mvc/)，并编辑当前项目 .csproj 文件，根据注释，删除 Nuget 包引用代码，并启用源码项目引用。