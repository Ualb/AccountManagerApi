using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace repository.Entities;

[Table("Sex")]
public class SexEntity
{
    [Key]
    public int SexId { get; set; }
    public string Name { get; set; }
    public string Symbol { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; }
}