using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace phonebook_api.Domain.Entities
{
    [Table("contacts")]
    public class Contact
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required, MaxLength(100)]
        [Column("first_name")]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        [Column("last_name")]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(100)]
        [Column("middle_name")]
        public string? MiddleName { get; set; }

        [MaxLength(150)]
        [Column("email")]
        public string? Email { get; set; }

        [Required]
        [Column("owner_id")]
        public long OwnerId { get; set; }

        [ForeignKey("OwnerId")]
        public User? Owner { get; set; }

        public List<Phone> Phones { get; set; } = new();
    }
}