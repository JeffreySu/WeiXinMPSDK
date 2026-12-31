/*----------------------------------------------------------------
    Copyright (C) 2026 Senparc

    文件名：WxOpenPayController.cs
    文件功能描述：小程序微信支付 V3 示例


    创建标识：Senparc - 20261231

    修改标识：Senparc - 20261231
    修改描述：将小程序支付 Demo 后端统一到线上 net10 Sample

----------------------------------------------------------------*/

using Microsoft.AspNetCore.Mvc;
using Senparc.CO2NET.AspNet.HttpUtility;
using Senparc.CO2NET.Extensions;
using Senparc.CO2NET.Utilities;
using Senparc.Weixin.Entities;
using Senparc.Weixin.Exceptions;
using Senparc.Weixin.Sample.Net8.Models.WxOpenPay;
using Senparc.Weixin.TenPayV3;
using Senparc.Weixin.TenPayV3.Apis;
using Senparc.Weixin.TenPayV3.Apis.BasePay;
using Senparc.Weixin.TenPayV3.Apis.BasePay.Entities;
using Senparc.Weixin.TenPayV3.Apis.Entities;
using Senparc.Weixin.TenPayV3.Entities;
using Senparc.Weixin.TenPayV3.Helpers;
using Senparc.Weixin.WxOpen.Containers;
using System.Collections.Concurrent;

namespace Senparc.Weixin.Sample.Net8.Controllers.WxOpen;

/// <summary>
/// 小程序微信支付 V3 示例。
/// 商品为虚拟示例商品，支付会产生真实扣款，金额最低为 1 分。
/// 当前接口服务于 Samples/WxOpen/Senparc.Weixin.WxOpen.AppDemo，默认对接 https://sdk.weixin.senparc.com。
/// </summary>
public class WxOpenPayController : Controller
{
    private static readonly IReadOnlyDictionary<string, WxOpenPayProduct> Products =
        new Dictionary<string, WxOpenPayProduct>(StringComparer.OrdinalIgnoreCase)
        {
            ["demo-1-cent"] = new("demo-1-cent", "1分钱支付测试商品", 1),
            ["demo-1-yuan"] = new("demo-1-yuan", "1元虚拟体验商品", 100),
            ["demo-10-yuan"] = new("demo-10-yuan", "10元虚拟体验商品", 1000)
        };

    private static readonly ConcurrentDictionary<string, WxOpenPayOrder> Orders = new();
    private static readonly ConcurrentDictionary<string, string> RefundOrders = new();

    private readonly ISenparcWeixinSettingForTenpayV3 _tenpayV3Setting;
    private readonly BasePayApis _basePayApis;

    public WxOpenPayController()
    {
        _tenpayV3Setting = Config.SenparcWeixinSetting.TenpayV3Setting;
        _basePayApis = new BasePayApis(_tenpayV3Setting);
    }

    /// <summary>
    /// 浏览器入口，用于查看小程序支付接口流程和商品选项。
    /// </summary>
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Products"] = Products.Values;
        return View();
    }

    [HttpGet]
    public IActionResult ProductsList()
    {
        return Json(new
        {
            success = true,
            products = Products.Values.Select(product => new
            {
                productId = product.ProductId,
                name = product.Name,
                priceInFen = product.PriceInFen
            })
        });
    }

    /// <summary>
    /// 创建订单并生成小程序 wx.requestPayment 所需的签名参数。
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWxOpenPayRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.SessionId) ||
            string.IsNullOrWhiteSpace(request.ProductId))
        {
            return BadRequest(new { success = false, message = "SessionId 和 ProductId 不能为空。" });
        }

        var session = GetSession(request.SessionId);
        if (session == null)
        {
            return Unauthorized(new { success = false, message = "小程序登录会话无效，请重新登录。" });
        }

        if (!Products.TryGetValue(request.ProductId, out var product))
        {
            return NotFound(new { success = false, message = "商品不存在。" });
        }

        var setting = Config.SenparcWeixinSetting;
        var orderNo = $"{setting.TenPayV3_MchId}{SystemTime.Now:yyyyMMddHHmmss}{TenPayV3Util.BuildRandomStr(6)}";
        var notifyUrl = GetWxOpenPayNotifyUrl();

        if (string.IsNullOrWhiteSpace(notifyUrl))
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                success = false,
                message = "无法生成小程序支付通知地址。"
            });
        }

        var order = new WxOpenPayOrder
        {
            OrderNo = orderNo,
            ProductId = product.ProductId,
            ProductName = product.Name,
            OpenId = session.OpenId,
            AmountInFen = product.PriceInFen
        };

        if (!Orders.TryAdd(orderNo, order))
        {
            return Conflict(new { success = false, message = "订单号重复，请重试。" });
        }

        try
        {
            WeixinTrace.SendCustomLog("WxOpenPay Create", $"orderNo={orderNo}, productId={product.ProductId}, notifyUrl={notifyUrl}");

            var requestData = new TransactionsRequestData(
                setting.WxOpenAppId,
                setting.TenPayV3_MchId,
                product.Name,
                orderNo,
                new TenpayDateTime(SystemTime.Now.AddMinutes(120).DateTime, false),
                HttpContext.UserHostAddress()?.ToString(),
                notifyUrl,
                null,
                new TransactionsRequestData.Amount
                {
                    currency = "CNY",
                    total = product.PriceInFen
                },
                new TransactionsRequestData.Payer(session.OpenId),
                null,
                null,
                null);

            var result = await _basePayApis.JsApiAsync(requestData);
            if (result.VerifySignSuccess != true || string.IsNullOrWhiteSpace(result.prepay_id))
            {
                Orders.TryRemove(orderNo, out _);
                throw new WeixinException("获取小程序支付 prepay_id 失败或响应签名校验失败。");
            }

            // 综合 Sample 的 TenPayV3_AppId 通常是公众号 AppId，小程序调起支付必须使用 WxOpenAppId 签名。
            var tenPayV3Info = new TenPayV3Info(setting)
            {
                AppId = setting.WxOpenAppId
            };
            var uiPackage = TenPaySignHelper.GetJsApiUiPackage(
                result.prepay_id,
                tenPayV3Info,
                JsApiAppType.WxOpen);

            return Json(new
            {
                success = true,
                orderNo,
                productId = product.ProductId,
                productName = product.Name,
                amountInFen = product.PriceInFen,
                appId = setting.WxOpenAppId,
                timeStamp = uiPackage.Timestamp,
                nonceStr = uiPackage.NonceStr,
                package = $"prepay_id={result.prepay_id}",
                signType = "RSA",
                paySign = uiPackage.Signature
            });
        }
        catch (Exception ex)
        {
            Orders.TryRemove(orderNo, out _);
            WeixinTrace.BaseExceptionLog(ex);
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                success = false,
                message = "创建支付订单失败：" + ex.Message
            });
        }
    }

    /// <summary>
    /// 小程序支付通知地址。只有验签成功且金额匹配时才更新订单状态。
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> PayNotifyUrl()
    {
        var returnData = new NotifyReturnData();

        try
        {
            var handler = new TenPayNotifyHandler(HttpContext, _tenpayV3Setting);
            var orderReturn = await handler.DecryptGetObjectAsync<OrderReturnJson>(false);

            WeixinTrace.SendCustomLog("WxOpenPay 支付通知", orderReturn.ToJson(true));

            if (orderReturn.VerifySignSuccess != true ||
                orderReturn.trade_state != "SUCCESS" ||
                !Orders.TryGetValue(orderReturn.out_trade_no, out var order) ||
                order.AmountInFen != orderReturn.amount?.total ||
                !string.Equals(orderReturn.mchid, _tenpayV3Setting.TenPayV3_MchId, StringComparison.Ordinal) ||
                !string.Equals(orderReturn.appid, Config.SenparcWeixinSetting.WxOpenAppId, StringComparison.Ordinal))
            {
                returnData.code = "FAIL";
                returnData.message = "支付通知验签、订单或金额校验失败。";
                return Json(returnData);
            }

            lock (order)
            {
                order.TransactionId = orderReturn.transaction_id;
                order.Status = "PAID";
                order.PaidTime ??= DateTime.UtcNow;
            }

            returnData.code = "SUCCESS";
            returnData.message = "成功";
            return Json(returnData);
        }
        catch (Exception ex)
        {
            WeixinTrace.BaseExceptionLog(ex);
            returnData.code = "FAIL";
            returnData.message = "支付通知处理失败。";
            return Json(returnData);
        }
    }

    /// <summary>
    /// 主动查询微信订单状态，适用于支付完成后通知尚未到达的情况。
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Query(string sessionId, string orderNo)
    {
        var error = GetOwnedOrder(sessionId, orderNo, out var order);
        if (error != null)
        {
            return error;
        }

        try
        {
            var result = await _basePayApis.OrderQueryByOutTradeNoAsync(
                new QueryRequestData(_tenpayV3Setting.TenPayV3_MchId, order.OrderNo));

            WeixinTrace.SendCustomLog("WxOpenPay Query", $"orderNo={order.OrderNo}, tradeState={result.trade_state}");

            if (result.VerifySignSuccess == true && result.trade_state == "SUCCESS")
            {
                if (result.amount?.total != order.AmountInFen)
                {
                    return Conflict(new { success = false, message = "微信订单金额与示例订单金额不一致。" });
                }

                lock (order)
                {
                    order.TransactionId = result.transaction_id;
                    order.Status = "PAID";
                    order.PaidTime ??= DateTime.UtcNow;
                }
            }

            return Json(new
            {
                success = result.VerifySignSuccess == true,
                order = ToOrderResult(order)
            });
        }
        catch (Exception ex)
        {
            WeixinTrace.BaseExceptionLog(ex);
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                success = false,
                message = "订单查询失败：" + ex.Message
            });
        }
    }

    /// <summary>
    /// 全额退款。只有已支付且尚未退款的订单可以退款。
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Refund([FromBody] WxOpenPayRequest request)
    {
        if (request == null)
        {
            return BadRequest(new { success = false, message = "退款请求不能为空。" });
        }

        var error = GetOwnedOrder(request.SessionId, request.OrderNo, out var order);
        if (error != null)
        {
            return error;
        }

        if (order.Status != "PAID" || string.IsNullOrWhiteSpace(order.TransactionId))
        {
            return Conflict(new { success = false, message = "订单尚未确认支付成功，暂不能退款。" });
        }

        lock (order)
        {
            if (order.Status == "REFUNDED")
            {
                return Ok(new { success = true, alreadyRefunded = true, order = ToOrderResult(order) });
            }

            order.RefundNo ??= $"RF{SystemTime.Now:yyyyMMddHHmmss}{TenPayV3Util.BuildRandomStr(8)}";
        }

        var refundNotifyUrl = GetWxOpenPayNotifyUrl()
            .Replace("/PayNotifyUrl", "/RefundNotifyUrl", StringComparison.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(refundNotifyUrl))
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                success = false,
                message = "无法生成小程序退款通知地址。"
            });
        }

        try
        {
            // 先登记退款单号，避免微信退款通知早于接口返回。
            RefundOrders[order.RefundNo] = order.OrderNo;

            var refundData = new RefundRequestData(
                order.TransactionId,
                null,
                order.RefundNo,
                "小程序支付 Demo 全额退款",
                refundNotifyUrl,
                null,
                new RefundRequestData.Amount(order.AmountInFen, null, order.AmountInFen, "CNY"),
                null);

            WeixinTrace.SendCustomLog("WxOpenPay Refund", $"orderNo={order.OrderNo}, refundNo={order.RefundNo}, notifyUrl={refundNotifyUrl}");

            var result = await _basePayApis.RefundAsync(refundData);
            if (result.VerifySignSuccess != true)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    success = false,
                    message = "退款请求响应签名校验失败。"
                });
            }

            if (result.status == "SUCCESS")
            {
                lock (order)
                {
                    order.Status = "REFUNDED";
                    order.RefundedTime ??= DateTime.UtcNow;
                }
            }

            return Json(new
            {
                success = true,
                order = ToOrderResult(order)
            });
        }
        catch (Exception ex)
        {
            WeixinTrace.BaseExceptionLog(ex);
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                success = false,
                message = "退款申请失败：" + ex.Message
            });
        }
    }

    /// <summary>
    /// 退款通知地址。
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> RefundNotifyUrl()
    {
        var returnData = new NotifyReturnData();

        try
        {
            var handler = new TenPayNotifyHandler(HttpContext, _tenpayV3Setting);
            var refund = await handler.DecryptGetObjectAsync<RefundNotifyJson>(false);

            WeixinTrace.SendCustomLog("WxOpenPay 退款通知", refund.ToJson(true));

            if (refund.VerifySignSuccess != true ||
                refund.refund_status != "SUCCESS" ||
                !RefundOrders.TryGetValue(refund.out_refund_no, out var orderNo) ||
                !Orders.TryGetValue(orderNo, out var order))
            {
                returnData.code = "FAIL";
                returnData.message = "退款通知验签或订单校验失败。";
                return Json(returnData);
            }

            lock (order)
            {
                order.Status = "REFUNDED";
                order.RefundedTime ??= DateTime.UtcNow;
            }

            returnData.code = "SUCCESS";
            returnData.message = "成功";
            return Json(returnData);
        }
        catch (Exception ex)
        {
            WeixinTrace.BaseExceptionLog(ex);
            returnData.code = "FAIL";
            returnData.message = "退款通知处理失败。";
            return Json(returnData);
        }
    }

    private string GetWxOpenPayNotifyUrl()
    {
        var configured = Config.SenparcWeixinSetting.TenPayV3_WxOpenTenpayNotify;
        if (!string.IsNullOrWhiteSpace(configured) &&
            configured.IndexOf("/WxOpenPay/PayNotifyUrl", StringComparison.OrdinalIgnoreCase) >= 0 &&
            configured.IndexOf("#{", StringComparison.Ordinal) < 0)
        {
            return configured;
        }

        var forwardedProto = Request.Headers["X-Forwarded-Proto"].ToString();
        var scheme = string.IsNullOrWhiteSpace(forwardedProto)
            ? Request.Scheme
            : forwardedProto.Split(',')[0].Trim();

        var forwardedHost = Request.Headers["X-Forwarded-Host"].ToString();
        var host = string.IsNullOrWhiteSpace(forwardedHost)
            ? Request.Host.Value
            : forwardedHost.Split(',')[0].Trim();

        if (!string.IsNullOrWhiteSpace(host) &&
            host.IndexOf("sdk.weixin.senparc.com", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            scheme = "https";
            host = "sdk.weixin.senparc.com";
        }

        return $"{scheme}://{host}/WxOpenPay/PayNotifyUrl";
    }

    private static SessionBag GetSession(string sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
        {
            return null;
        }

        return SessionContainer.GetSession(sessionId);
    }

    private IActionResult GetOwnedOrder(
        string sessionId,
        string orderNo,
        out WxOpenPayOrder order)
    {
        order = null;
        var session = GetSession(sessionId);
        if (session == null)
        {
            return Unauthorized(new { success = false, message = "小程序登录会话无效，请重新登录。" });
        }

        if (string.IsNullOrWhiteSpace(orderNo) || !Orders.TryGetValue(orderNo, out var foundOrder))
        {
            return NotFound(new { success = false, message = "订单不存在。" });
        }

        order = foundOrder;
        if (!string.Equals(order.OpenId, session.OpenId, StringComparison.Ordinal))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { success = false, message = "订单不属于当前用户。" });
        }

        return null;
    }

    private static object ToOrderResult(WxOpenPayOrder order)
    {
        return new
        {
            orderNo = order.OrderNo,
            productId = order.ProductId,
            productName = order.ProductName,
            amountInFen = order.AmountInFen,
            status = order.Status,
            transactionId = order.TransactionId,
            refundNo = order.RefundNo,
            createdTime = order.CreatedTime,
            paidTime = order.PaidTime,
            refundedTime = order.RefundedTime
        };
    }
}
