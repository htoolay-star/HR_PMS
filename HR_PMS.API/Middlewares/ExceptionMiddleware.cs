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
                context.Response.ContentType = "application/json";

                var statusCode = (int)HttpStatusCode.InternalServerError;
                var message = AuthMessages.System.InternalServerError;
                object? errors = null;

                if (ex is ValidationException valEx)
                {
                    statusCode = (int)HttpStatusCode.BadRequest;
                    message = "Validation failed.";

                    errors = valEx.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(x => x.ErrorMessage).ToArray()
                        );
                }
                else if (ex is AppException appEx)
                {
                    statusCode = appEx.StatusCode;
                    message = appEx.Message;
                }
                else if (ex is InvalidOperationException)
                {
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    message = env.IsDevelopment() ? ex.Message : AuthMessages.System.InternalServerError;
                }
                else if (ex is UnauthorizedAccessException)
                {
                    statusCode = (int)HttpStatusCode.Unauthorized;
                    message = ex.Message;
                }

                if (statusCode == (int)HttpStatusCode.InternalServerError && !env.IsDevelopment())
                {
                    message = AuthMessages.System.InternalServerError;
                }

                context.Response.StatusCode = statusCode;

                var response = env.IsDevelopment()
                    ? new ErrorResponse(statusCode, message, errors, ex.StackTrace?.ToString())
                    : new ErrorResponse(statusCode, message, errors);

                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };
                var json = JsonSerializer.Serialize(response, options);

                await context.Response.WriteAsync(json);
            }
        }
    }
}
