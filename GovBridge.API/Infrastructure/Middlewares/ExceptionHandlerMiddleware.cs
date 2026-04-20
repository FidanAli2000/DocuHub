using Common.Exceptions;
using Common.GlobalExceptionsResponses;
using FluentValidation;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace A.StoreApp.Infrastructure.Middlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context); // Sorğunu ötürürük
            }
            catch (BadRequestException error)
            {
                // İstifadəçi yanlış müraciət edəndə (400)
                var message = new ErrorResponse(error.Message, ErrorType.BAD_REQUEST);
                await WriteError(context, HttpStatusCode.BadRequest, message);
            }
            catch (ValidationException error)
            {
                // Məlumatlar validasiyadan keçməyəndə (400)
                var message = new ErrorResponse(error.Errors.First().ErrorMessage, ErrorType.VALIDATION_ERROR);
                await WriteError(context, HttpStatusCode.BadRequest, message);
            }
            catch (Exception error)
            {
                // Gözlənilməz hər hansı digər xəta olanda (500)
                var message = new ErrorResponse("Daxili server xətası baş verdi!", ErrorType.INTERNAL_SERVER_ERROR);
                await WriteError(context, HttpStatusCode.InternalServerError, message);
            }
        }

        private static async Task WriteError(HttpContext context, HttpStatusCode httpStatusCode, ErrorResponse errorResponse)
        {
            var statusCode = (int)httpStatusCode;
            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json; charset=utf-8";

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var json = JsonSerializer.Serialize(errorResponse, options);
            await context.Response.WriteAsync(json);
        }
    }
}