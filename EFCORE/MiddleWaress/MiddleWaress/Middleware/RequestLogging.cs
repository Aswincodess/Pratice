using System.Diagnostics;

namespace MiddleWaress.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Get request path and time
            var requestPath = context.Request.Path;
            var requestTime = DateTime.Now;

            // Start measuring execution time
            var stopwatch = Stopwatch.StartNew();

            Console.WriteLine("========== REQUEST STARTED ==========");
            Console.WriteLine("Request Path: " + requestPath);
            Console.WriteLine("Request Time: " + requestTime);

            // Pass request to the next middleware
            await _next(context);

            // Stop measuring execution time
            stopwatch.Stop();

            Console.WriteLine("Request Completed");
            Console.WriteLine("Execution Time: " +
                              stopwatch.ElapsedMilliseconds + " ms");
            Console.WriteLine("=====================================");
        }
    }
}