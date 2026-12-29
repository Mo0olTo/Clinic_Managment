namespace Clinic_Managment.Exceptions
{
    public class AppExceptions : Exception
    {
        public  int StatusCode { get; set; }

        public AppExceptions(string message , int statusCode):base(message)
        {
            StatusCode = statusCode;

        }

    }
}
