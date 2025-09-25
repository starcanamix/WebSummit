namespace Inovatec.WebSummit.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        #region Private fields

        private readonly RequestDelegate _next;
        private readonly IWebHostEnvironment _env;

        #endregion

        public ExceptionHandlingMiddleware(RequestDelegate next, IWebHostEnvironment env)
        {
            _next = next;
            _env = env;
        }

        /// <summary>
        /// Handles unhandled exceptions during HTTP request processing.
        /// In production environments, it catches exceptions,
        /// and returns a standardized 500 Internal Server Error response without exposing sensitive details.
        /// In development environments, it rethrows the exception allowing the request to proceed to the next middleware,
        /// without modifying the response
        /// </summary>
        /// <param name="context">The current HTTP context.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                if (_env.EnvironmentName == "Development")
                {
                    throw;
                }

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";

                var response = new
                {
                    message = "Internal Server Error",
                };

                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }
}