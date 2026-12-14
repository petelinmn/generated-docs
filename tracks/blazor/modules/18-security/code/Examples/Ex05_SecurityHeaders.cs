// Example: response headers that limit what a page may do.
// Module: blazor/18-security (expert)
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Examples;

public static class Ex05_SecurityHeaders
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) =>
        app.Use((context, next) =>
        {
            var headers = context.Response.Headers;
            headers.XContentTypeOptions = "nosniff";
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            // Directives that do not restrict scripts, so the framework keeps working.
            headers.Append("Content-Security-Policy", "base-uri 'self'; object-src 'none'");
            return next(context);
        });
}
