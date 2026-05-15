using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Text.Json;

namespace SCGP.Api.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Intenta seguir con la petición normal
                await _next(context);
            }
            catch (Exception ex)
            {
                // Si algo falla, atrapa el error aquí
                await ManejarExceptionAsync(context, ex);
            }
        }

        private Task ManejarExceptionAsync(HttpContext context, Exception exception)
        {
            HttpStatusCode statusCode;
            string mensaje;

            // Determinar el código de respuesta según el tipo de excepción
            switch (exception)
            {
                case ArgumentNullException:
                case ArgumentException:
                case InvalidOperationException:
                    statusCode = HttpStatusCode.BadRequest; // 400
                    mensaje = exception.Message;
                    break;

                case SecurityTokenException:
                    statusCode = HttpStatusCode.BadRequest; // 400
                    mensaje = $"Error al generar token: {exception.Message}";
                    break;

                case UnauthorizedAccessException:
                    statusCode = HttpStatusCode.Unauthorized; // 401
                    mensaje = exception.Message;
                    break;

                case KeyNotFoundException:
                    statusCode = HttpStatusCode.NotFound; // 404
                    mensaje = exception.Message;
                    break;

                default:
                    statusCode = HttpStatusCode.InternalServerError; // 500
                    mensaje = "Ocurrió un error inesperado en el servidor: " + exception.Message;
                    break;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var respuesta = JsonSerializer.Serialize(new
            {
                detail = mensaje,
                type = exception.GetType().Name,
                status = (int)statusCode
            });

            return context.Response.WriteAsync(respuesta);
        }
    }
}
