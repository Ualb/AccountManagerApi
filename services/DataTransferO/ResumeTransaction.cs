namespace services.DataTransferO;

public class ResumeTransaction
{
    public int TransactionId { get; set; }
    public int TransactionTypeId { get; set; }
    public string? TransactionTypeName { get; set; }
    public double Amount { get; set; }
    public double CustomerAmount { get; set; }
    public DateTime CreateAt { get; set; }
}