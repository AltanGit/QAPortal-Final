// Dosya: Models/Entities/BaseEntity.cs
using System.ComponentModel.DataAnnotations;

namespace QAPortal.Models.Entities
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }
    }
}
