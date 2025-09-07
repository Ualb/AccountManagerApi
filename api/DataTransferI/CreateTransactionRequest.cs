namespace api.DataTransferI;

public class CreateTransactionRequest
{
    public string FromAccountNumber { get; set; } = string.Empty;
    public string? ToAccountNumber { get; set; }
    public double Amount { get; set; }
    public int TypeId { get; set; } // 1=Debit, 2=Credit
}