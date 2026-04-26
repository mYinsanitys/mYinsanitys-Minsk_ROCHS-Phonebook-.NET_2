using System.ComponentModel.DataAnnotations;

namespace phonebook_api.Application.DTOs.Phones
{
    public class UpdatePhoneRequest
    {
        [Required]
        [StringLength(30)]
        public string Number { get; set; } = string.Empty;

        [Required]
        public long PhoneTypeId { get; set; }
    }
}