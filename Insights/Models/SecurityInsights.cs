namespace Insights.Models;

public record SecurityInsights
{
    public string Isin { get; set; } = string.Empty;
    public string SecurityName { get; set; } = string.Empty;
    public int TotalTransactions { get; set; }
    public int BuyTransactions { get; set; }
    public int SellTransactions { get; set; }
    public int DividendTransactions { get; set; }
    public decimal TotalBuyAmount { get; set; }
    public decimal TotalSellAmount { get; set; }
    public decimal NetAmount { get; set; }
    public decimal TotalDividends { get; set; }
    public decimal TotalCommissions { get; set; }
    public decimal TotalTaxes { get; set; }
    public string Currency { get; set; } = string.Empty;
    public IList<DateTime> TransactionDates { get; init; } = [];
}
