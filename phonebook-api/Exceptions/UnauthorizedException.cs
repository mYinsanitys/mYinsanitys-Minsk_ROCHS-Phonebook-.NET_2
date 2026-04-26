namespace phonebook_api.Application.Exceptions
{
    public class UnauthorizedException : ApiException
    {
        public UnauthorizedException(string message) : base(message, 401)
        {
        }
    }
}