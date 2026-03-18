using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Shared.Constants
{
    public static class IdentityMessages
    {
        // Success Messages
        public const string Success = "Success";
        public const string RoleAssigned = "Role assigned successfully.";
        public const string RoleRevoked = "Role revoked successfully.";
        public const string RoleDeleted = "Role deleted successfully.";
        public const string RoleUpdated = "Role updated successfully.";

        // Error Messages
        public const string Failed = "An unexpected error occurred.";
        public const string Unauthorized = "Access Denied: You don't have enough permission.";
        public const string RoleNotFound = "The specified role could not be found.";
        public const string CannotDeleteSystemRole = "System roles are core to the application and cannot be deleted.";
        public const string UserAlreadyHasRole = "This user is already in this role.";
    }
}
