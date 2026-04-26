namespace phonebook_api.Application.DTOs.Phones
{
    public class PhoneFilterRequest
    {
        public string? Search { get; set; }          // фильтр по номеру телефона
        public long? PhoneTypeId { get; set; }      // фильтр по типу телефона
        public int PageNumber { get; set; } = 1;    // номер страницы
        public int PageSize { get; set; } = 10;     // размер страницы
    }
}