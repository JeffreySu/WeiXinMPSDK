namespace Senparc.Weixin.Sample.Net8.Models.WxOpenPay;

/// <summary>
/// 小程序支付 Demo 商品。价格由服务端决定。
/// </summary>
public sealed record WxOpenPayProduct(string ProductId, string Name, int PriceInFen);

/// <summary>
/// 创建小程序支付订单请求。
/// </summary>
public class CreateWxOpenPayRequest
{
    public string SessionId { get; set; }

    public string ProductId { get; set; }
}

/// <summary>
/// 查询或退款请求。
/// </summary>
public class WxOpenPayRequest
{
    public string SessionId { get; set; }

    public string OrderNo { get; set; }
}

/// <summary>
/// 小程序支付 Demo 订单。
/// </summary>
public class WxOpenPayOrder
{
    public string OrderNo { get; set; }

    public string ProductId { get; set; }

    public string ProductName { get; set; }

    public string OpenId { get; set; }

    public int AmountInFen { get; set; }

    public string TransactionId { get; set; }

    public string RefundNo { get; set; }

    public string Status { get; set; } = "CREATED";

    public DateTime CreatedTime { get; set; } = DateTime.UtcNow;

    public DateTime? PaidTime { get; set; }

    public DateTime? RefundedTime { get; set; }
}
