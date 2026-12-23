namespace Extractor.Models;

public record Transaction
{
    public DateTime Date { get; set; }
    public DateTime? ValueDate { get; set; }
    public string? TransactionType { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Reference { get; set; }
    public string? Isin { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal? Tax { get; set; }
}
