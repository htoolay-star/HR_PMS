using FluentValidation;
using HR_PMS.Shared.Constants;
using HR_PMS.Shared.DTOs.AuthDtos;
using HR_PMS.Shared.Exceptions;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HR_PMS.API.Middlewares
{
    public class ExceptionMiddleware(RequestDelegate next, IHostEnvironment env, ILogger<ExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);

                var (statusCode, message, errors) = MapException(ex);

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = statusCode;

                var response = env.IsDevelopment()
                    ? new ErrorResponse(statusCode, message, errors, ex.StackTrace?.ToString())
                    : new ErrorResponse(statusCode, message, errors);

                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                await context.Response.WriteAsJsonAsync(response, options);
            }
        }

        private (int StatusCode, string Message, object? Errors) MapException(Exception ex) => ex switch
        {
            ValidationException valEx => (
                (int)HttpStatusCode.BadRequest,
                "Validation failed.",
                valEx.Errors.GroupBy(e => e.PropertyName).ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage).ToArray())
            ),

            AppException appEx => (appEx.StatusCode, appEx.Message, null),

            UnauthorizedAccessException => ((int)HttpStatusCode.Unauthorized, ex.Message, null),

            Microsoft.Data.SqlClient.SqlException => ((int)HttpStatusCode.BadRequest, ex.Message, null),

            InvalidOperationException => (
                (int)HttpStatusCode.InternalServerError,
                env.IsDevelopment() ? ex.Message : AuthMessages.System.InternalServerError,
                null
            ),

            _ => ((int)HttpStatusCode.InternalServerError, AuthMessages.System.InternalServerError, null)
        };
    }
}
