using HR_PMS.Domain.Entities;
using HR_PMS.Shared.Core.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Domain.Interfaces
{
    public interface IRoleRepository
    {
        Task<Role?> GetByNameAsync(string name);
        Task AddAsync(Role role);
        Task<bool> AnyAsync(string name);
        Task<IEnumerable<Role>> GetAllAsync();

        Task<ServiceResult> UpsertRoleAsync(Role role);
        Task<ServiceResult> AssignUserRoleAsync(int userId, byte roleId, int assignedBy);
        Task<ServiceResult> RevokeUserRoleAsync(int userId, byte roleId, int revokedBy);
        Task<ServiceResult> DeleteRoleAsync(byte roleId, int deletedBy);
    }
}
