using Dapper;
using HR_PMS.Domain.Data;
using HR_PMS.Domain.Entities;
using HR_PMS.Domain.Interfaces;
using HR_PMS.Shared.Constants;
using HR_PMS.Shared.Core.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace HR_PMS.Domain.Repositories
{
    public class RoleRepository(AppDbContext context) : IRoleRepository
    {
        private readonly IDbConnection _dbConnection = context.Database.GetDbConnection();

        public async Task<Role?> GetByNameAsync(string name)
            => await context.Roles.FirstOrDefaultAsync(r => r.Name == name);

        public async Task AddAsync(Role role) => await context.Roles.AddAsync(role);

        public async Task<bool> AnyAsync(string name)
            => await context.Roles.AnyAsync(r => r.Name == name);

        public async Task<IEnumerable<Role>> GetAllAsync()
        => await context.Roles.OrderByDescending(r => r.RoleLevel).ToListAsync();

        public async Task<ServiceResult> UpsertRoleAsync(Role role)
        {
            var parameters = new
            {
                RoleId = role.RoleId == 0 ? (byte?)null : role.RoleId,
                Name = role.Name,
                Description = role.Description,
                RoleLevel = role.RoleLevel,
                IsActive = role.IsActive
            };

            var newId = await _dbConnection.QuerySingleOrDefaultAsync<int>(
                "[Identity].[usp_UpsertRole]",
                parameters,
                commandType: CommandType.StoredProcedure);

            return ServiceResult.Ok(IdentityMessages.RoleUpdated, newId);
        }

        public async Task<ServiceResult> AssignUserRoleAsync(int userId, byte roleId, int assignedBy)
        {
            var parameters = new { UserId = userId, RoleId = roleId, AssignedBy = assignedBy };

            var result = await _dbConnection.QueryFirstOrDefaultAsync<string>(
                "[Identity].[usp_AssignUserRole]",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result == IdentityMessages.Success
                ? ServiceResult.Ok(IdentityMessages.RoleAssigned)
                : ServiceResult.Failure(result ?? IdentityMessages.Failed);
        }

        public async Task<ServiceResult> RevokeUserRoleAsync(int userId, byte roleId, int revokedBy)
        {
            var parameters = new { UserId = userId, RoleId = roleId, RevokedBy = revokedBy };

            var result = await _dbConnection.QueryFirstOrDefaultAsync<string>(
                "[Identity].[usp_RevokeUserRole]",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result == IdentityMessages.Success
                ? ServiceResult.Ok(IdentityMessages.RoleRevoked)
                : ServiceResult.Failure(result ?? IdentityMessages.Failed);
        }

        public async Task<ServiceResult> DeleteRoleAsync(byte roleId, int deletedBy)
        {
            var parameters = new { RoleId = roleId, DeletedBy = deletedBy };

            var result = await _dbConnection.QueryFirstOrDefaultAsync<string>(
                "[Identity].[usp_DeleteRole]",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result == IdentityMessages.Success
                ? ServiceResult.Ok(IdentityMessages.RoleDeleted)
                : ServiceResult.Failure(result ?? IdentityMessages.Failed);
        }
    }
}
