namespace phonebook_api.Application.Exceptions
{
    public class ForbiddenException : ApiException
    {
        public ForbiddenException(string message) : base(message, 403)
        {
        }
    }
}