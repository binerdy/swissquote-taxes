namespace Insights.Models;

public record PortfolioInsights
{
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountHolder { get; set; } = string.Empty;
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public IList<SecurityInsights> Securities { get; init; } = [];
    public IDictionary<string, int> TransactionsByType { get; init; } = new Dictionary<string, int>();
    public IDictionary<string, decimal> AmountByCurrency { get; init; } = new Dictionary<string, decimal>();
    public decimal TotalCommissions { get; set; }
    public decimal TotalTaxes { get; set; }
}
