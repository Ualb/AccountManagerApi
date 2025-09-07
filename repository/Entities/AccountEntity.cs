using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace repository.Entities;

[Table("Account")]
public class AccountEntity
{
    [Key]
    public int AccountId { get; set; }
    public string Number { get; set; } // UUID v7
    public double Amount { get; set; }
    public int CustomerId { get; set; }
    public int CurrencyId { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; }

    public CustomerEntity Customer { get; set; }
    public CurrencyEntity Currency { get; set; }
}