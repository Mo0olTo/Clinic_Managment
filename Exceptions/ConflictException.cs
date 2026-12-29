namespace Clinic_Managment.Exceptions
{
    public class ConflictException : AppExceptions
    {
        public ConflictException(string message) : base(message, StatusCodes.Status409Conflict)
        {
        }
    }
}
