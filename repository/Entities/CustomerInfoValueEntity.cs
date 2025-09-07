using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace repository.Entities;

[Table("CustomerInfoValue")]

public class CustomerInfoValueEntity
{
    [Key]
    public int CustomerInfoValueId { get; set; }
    public int CustomerId { get; set; }
    public int InfoTypeId { get; set; }
    public string Value { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; }

    public CustomerEntity Customer { get; set; }
    public InfoTypeEntity InfoType { get; set; }
}