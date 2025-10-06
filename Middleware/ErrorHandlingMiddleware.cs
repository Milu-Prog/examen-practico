using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace BoticaOnlineAPI.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        public ErrorHandlingMiddleware(RequestDelegate next) { _next = next; }

        public async Task Invoke(HttpContext context)
        {
            try { await _next(context); }
            catch(Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var code = 500;
            var internalCode = "ERR_INTERNAL";
            var details = ex.Message;

            if (ex is KeyNotFoundException) { code = 404; internalCode = "ERR_NOT_FOUND"; }
            else if (ex is UnauthorizedAccessException) { code = 403; internalCode = "ERR_FORBIDDEN"; }
            else if (ex is ArgumentException) { code = 400; internalCode = "ERR_VALIDATION"; }
            else if (ex is InvalidOperationException) { code = 409; internalCode = "ERR_CONFLICT"; }

            var error = new {
                status = code,
                message = (code==500) ? "Error del servidor" : ex.Message,
                errorCode = internalCode,
                details = details,
                timestamp = DateTime.UtcNow,
                path = context.Request.Path
            };
            var result = JsonSerializer.Serialize(error);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = code;
            return context.Response.WriteAsync(result);
        }
    }
}
