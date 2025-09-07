using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace repository.Entities;

[Table("InfoType")]
public class InfoTypeEntity
{
    [Key]
    public int InfoTypeId { get; set; }
    public string Name { get; set; }
    public bool IsMandatory { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; }
}