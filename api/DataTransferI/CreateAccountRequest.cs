namespace api.DataTransferI;

public class CreateAccountRequest
{
    public int CustomerId { get; set; }
    public double BaseAmount { get; set; }
    public int CurrencyId { get; set; }
}