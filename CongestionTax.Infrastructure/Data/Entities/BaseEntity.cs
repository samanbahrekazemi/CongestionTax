using System.ComponentModel.DataAnnotations;

namespace CongestionTax.Infrastructure.Data.Entities
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }
    }
}
