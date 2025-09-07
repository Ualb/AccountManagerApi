using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace repository.Entities;

[Table("Currency")]
public class CurrencyEntity
{
    [Key]
    public int CurrencyId { get; set; }
    public string Name { get; set; }
    public string Symbol { get; set; }
    public string ISOCode { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; }
}