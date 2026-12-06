using Microsoft.Data.SqlClient;

namespace StudentManagement.API.Middleware
{
    /// <summary>
    /// Converts unhandled exceptions into consistent JSON { message } responses.
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while processing request.");

                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    await WriteAsync(context, StatusCodes.Status409Conflict,
                        "A record with the same unique value already exists.");
                }
                else if (ex.Number == 547)
                {
                    await WriteAsync(context, StatusCodes.Status400BadRequest,
                        "The request references a record that does not exist, or the record is in use.");
                }
                else
                {
                    await WriteAsync(context, StatusCodes.Status500InternalServerError,
                        "A database error occurred.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception while processing request.");

                await WriteAsync(context, StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred.");
            }
        }

        private static async Task WriteAsync(
            HttpContext context, int statusCode, string message)
        {
            if (context.Response.HasStarted)
                return;

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new { message });
        }
    }
}
