using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace repository.Entities;

[Table("Transaction")]
public class TransactionEntity
{
    [Key]
    public int TransactionId { get; set; }
    public int FromAccount { get; set; }
    public int? ToAccount { get; set; }
    public int TransactionTypeId { get; set; }
    public double Amount { get; set; }

    public bool IsCommited { get; set; } = false;
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
}