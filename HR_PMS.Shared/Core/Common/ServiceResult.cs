using HR_PMS.Shared.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.Core.Common
{
    public class ServiceResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }

        public static ServiceResult Ok(string message = IdentityMessages.Success, object? data = null)
            => new() { IsSuccess = true, Message = message, Data = data };

        public static ServiceResult Failure(string message = IdentityMessages.Failed)
            => new() { IsSuccess = false, Message = message };
    }
}
