using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.DTOs.AuthDtos
{
    public record ChangeEmailRequest(
        string NewEmail,
        string ConfirmEmail,
        string Password
    );
}
