using Microsoft.AspNetCore.Http;

namespace HospitalManagementSystemweb.Security
{
    // SC-INP-E05 / POL-INP-08:
    // Apply security headers to HTTP responses.
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;

                headers["Content-Security-Policy"] =
                    "default-src 'self'; " +
                    "script-src 'self'; " +
                    "style-src 'self' 'unsafe-inline'; " +
                    "img-src 'self' data:; " +
                    "font-src 'self'; " +
                    "connect-src 'self'; " +
                    "object-src 'none'; " +
                    "frame-src 'none'; " +
                    "frame-ancestors 'none'; " +
                    "base-uri 'self'; " +
                    "form-action 'self';";

                headers["X-Frame-Options"] = "DENY";

                headers["X-Content-Type-Options"] = "nosniff";

                headers["Referrer-Policy"] = "no-referrer";

                return Task.CompletedTask;
            });

            await _next(context);
        }
    }
}