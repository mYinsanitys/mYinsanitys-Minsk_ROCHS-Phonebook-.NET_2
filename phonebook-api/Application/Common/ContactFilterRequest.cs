using System.ComponentModel.DataAnnotations;

namespace phonebook_api.Application.DTOs.Contacts
{
    public class ContactFilterRequest
    {
        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;

        [StringLength(100)]
        public string? Search { get; set; }
    }
}