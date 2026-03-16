using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.DTOs.AuthDtos
{
    public class ErrorResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public object? Errors { get; set; }
        public string? Details { get; set; }

        public ErrorResponse(int statusCode, string message, object? errors = null, string? details = null)
        {
            StatusCode = statusCode;
            Message = message;
            Errors = errors;
            Details = details;
        }
    }
}
