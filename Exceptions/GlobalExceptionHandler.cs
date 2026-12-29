using Microsoft.AspNetCore.Diagnostics;

namespace Clinic_Managment.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var result = exception is AppExceptions app
                ? Results.Problem(statusCode: app.StatusCode, detail: app.Message, instance: httpContext.Request.Path)
                : Results.Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "An unxpected Error occurred ",
                                    instance: httpContext.Request.Path);

            await result.ExecuteAsync(httpContext);
            return true;
        }
    }
}
