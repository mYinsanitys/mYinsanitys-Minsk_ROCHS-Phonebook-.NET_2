using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace phonebook_api.Domain.Entities
{
    [Table("roles")]
    [Index(nameof(Name), IsUnique = true)]
    public class Role
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required, MaxLength(50)]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        public List<User> Users { get; set; } = new();
    }
}