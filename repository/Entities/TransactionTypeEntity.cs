using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace repository.Entities;

[Table("TransactionType")]
public class TransactionTypeEntity
{
    [Key]
    public int TransactionTypeId { get; set; }
    public string Name { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; }
}