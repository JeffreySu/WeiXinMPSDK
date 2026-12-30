namespace Senparc.Weixin.Sample.WxOpen.Models.WxOpenPay;

public sealed record WxOpenPayProduct(string ProductId, string Name, int PriceInFen);

public sealed class CreateWxOpenPayRequest
{
    public required string SessionId { get; set; }

    public required string ProductId { get; set; }
}

public sealed class WxOpenPayRequest
{
    public required string SessionId { get; set; }

    public required string OrderNo { get; set; }
}

public sealed class WxOpenPayOrder
{
    public required string OrderNo { get; init; }

    public required string ProductId { get; init; }

    public required string ProductName { get; init; }

    public required string OpenId { get; init; }

    public int AmountInFen { get; init; }

    public string? TransactionId { get; set; }

    public string? RefundNo { get; set; }

    public string Status { get; set; } = "CREATED";

    public DateTime CreatedTime { get; init; } = DateTime.UtcNow;

    public DateTime? PaidTime { get; set; }

    public DateTime? RefundedTime { get; set; }
}
