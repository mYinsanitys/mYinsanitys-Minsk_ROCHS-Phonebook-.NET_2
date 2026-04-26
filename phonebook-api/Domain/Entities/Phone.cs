using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace phonebook_api.Domain.Entities
{
    [Table("phones")]
    public class Phone
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required, MaxLength(30)]
        [Column("number")]
        public string Number { get; set; } = string.Empty;

        [Required]
        [Column("contact_id")]
        public long ContactId { get; set; }

        [ForeignKey("ContactId")]
        public Contact? Contact { get; set; }

        [Required]
        [Column("phone_type_id")]
        public long PhoneTypeId { get; set; }

        [ForeignKey("PhoneTypeId")]
        public PhoneType? PhoneType { get; set; }
    }
}