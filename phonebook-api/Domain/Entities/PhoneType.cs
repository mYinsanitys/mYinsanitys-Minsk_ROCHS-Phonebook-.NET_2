using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace phonebook_api.Domain.Entities
{
    [Table("phone_types")]
    [Index(nameof(Name), IsUnique = true)]
    public class PhoneType
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required, MaxLength(50)]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        public List<Phone> Phones { get; set; } = new();
    }
}