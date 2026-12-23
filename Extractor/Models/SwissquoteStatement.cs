namespace Extractor.Models;

public record SwissquoteStatement
{
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountHolder { get; set; } = string.Empty;
    public DateTime StatementDate { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public IList<Transaction> Transactions { get; init; } = [];
    public decimal OpeningBalance { get; set; }
    public decimal ClosingBalance { get; set; }
}
