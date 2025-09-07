using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace repository.Entities;

[Table("TransactionConfirm")]
public class TransactionConfirmEntity
{
    [Key]
    public int TransactionConfirmId { get; set; }
    public int TransactionId { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime ConfirmedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; }
}