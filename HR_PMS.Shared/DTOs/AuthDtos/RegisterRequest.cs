using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.DTOs.AuthDtos
{
    public record RegisterRequest(
        string Username,
        string Email,
        string Password,
        string ConfirmPassword,
        DateOnly? DateOfBirth = null,
        byte Gender = 0
    );
}
