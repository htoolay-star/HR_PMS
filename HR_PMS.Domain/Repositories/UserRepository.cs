using Dapper;
using HR_PMS.Domain.Data;
using HR_PMS.Domain.Entities;
using HR_PMS.Domain.Interfaces;
using HR_PMS.Shared.Constants;
using HR_PMS.Shared.DTOs.AuthDtos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace HR_PMS.Domain.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        private readonly string _connectionString;

        public UserRepository(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new Exception(AuthMessages.Infrastructure.ConnectionStringNotFound);
        }

        #region EF Core Methods (Read & Basic Add)

        private IQueryable<User> GetBaseQuery() =>
        _context.Users
            .Include(u => u.UserRoleUsers)
                .ThenInclude(ur => ur.Role)
            .Where(u => !u.IsDeleted);

        public async Task<User?> GetByPublicIdAsync(Guid publicId)
        {
            return await GetBaseQuery().FirstOrDefaultAsync(u => u.PublicId == publicId);
        }

        public async Task<User?> GetByRefreshTokenAsync(string refreshToken)
        {
            return await GetBaseQuery().FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
        }

        public async Task AddAsync(User user) => await _context.Users.AddAsync(user);

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await GetBaseQuery().FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<string>> GetUserRolesAsync(int userId)
        {
            var connection = await GetOpenConnectionAsync();

            const string sql = @"
                SELECT r.Name 
                FROM [Identity].[Roles] r
                INNER JOIN [Identity].[UserRoles] ur ON r.RoleId = ur.RoleId
                WHERE ur.UserId = @UserId AND r.IsActive = 1";

            return await connection.QueryAsync<string>(sql, new { UserId = userId });
        }

        #endregion

        #region Dapper Methods (Write & Complex Queries)

        public async Task<Guid?> CreateUserWithSpAsync(User user, byte defaultRoleId)
        {
            var connection = await GetOpenConnectionAsync();

            var parameters = new
            {
                Username = user.Username,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                DOB = user.DateOfBirth?.ToDateTime(TimeOnly.MinValue),
                Gender = user.Gender,
                DefaultRoleId = defaultRoleId,
            };

            var result = await connection.QuerySingleOrDefaultAsync<dynamic>(
                "[Identity].[usp_CreateUser]",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result != null ? (Guid)result.PublicId : null;
        }

        public async Task<bool> PatchUserAsync(Guid publicId, UpdateUserRequest request)
        {
            var connection = await GetOpenConnectionAsync();
            var updateFields = new List<string>();
            var parameters = new DynamicParameters();

            parameters.Add("PublicId", publicId);

            if (request.Username != null) { updateFields.Add("Username = @Username"); parameters.Add("Username", request.Username); }
            if (request.ProfilePictureUrl != null) { updateFields.Add("ProfilePictureUrl = @Pic"); parameters.Add("Pic", request.ProfilePictureUrl); }

            if (request.DateOfBirth != null)
            {
                updateFields.Add("DateOfBirth = @DOB");
                parameters.Add("DOB", request.DateOfBirth.Value.ToDateTime(TimeOnly.MinValue));
            }

            if (request.Gender != null) { updateFields.Add("Gender = @Gender"); parameters.Add("Gender", request.Gender); }

            if (!updateFields.Any()) return false;

            var sql = $"UPDATE [Identity].[Users] SET {string.Join(", ", updateFields)} WHERE PublicId = @PublicId";

            return await connection.ExecuteAsync(sql, parameters) > 0;
        }

        public async Task<bool> UpdatePasswordHashAsync(Guid publicId, string newHash)
        {
            var connection = await GetOpenConnectionAsync();
            var sql = @"
                UPDATE [Identity].[Users] 
                SET PasswordHash = @Hash
                WHERE PublicId = @PublicId";

            return await connection.ExecuteAsync(sql, new { Hash = newHash, PublicId = publicId }) > 0;
        }

        public async Task<bool> UpdateEmailAsync(Guid publicId, string newEmail)
        {
            var connection = await GetOpenConnectionAsync();
            var sql = "UPDATE [Identity].[Users] SET Email = @Email WHERE PublicId = @PublicId";
            return await connection.ExecuteAsync(sql, new { Email = newEmail, PublicId = publicId }) > 0;
        }

        public async Task<bool> ExistsAsync(string email)
        {
            var connection = await GetOpenConnectionAsync();
            var sql = "SELECT COUNT(1) FROM [Identity].[Users] WHERE Email = @Email";
            return await connection.ExecuteScalarAsync<int>(sql, new { Email = email }) > 0;
        }

        public async Task<bool> UpdateProfilePictureAsync(Guid publicId, string? imageUrl)
        {
            var connection = await GetOpenConnectionAsync();
            const string sql = "UPDATE [Identity].[Users] SET ProfilePictureUrl = @ImageUrl WHERE PublicId = @PublicId";
            return await connection.ExecuteAsync(sql, new { ImageUrl = imageUrl, PublicId = publicId }) > 0;
        }

        public async Task<bool> SoftDeleteUserAsync(Guid publicId)
        {
            var connection = await GetOpenConnectionAsync();
            const string sql = @"
                UPDATE [Identity].[Users] 
                SET IsDeleted = 1, 
                DeletedAt = GETUTCDATE(),
                RefreshToken = NULL,       
                RefreshTokenExpiryTime = NULL
                WHERE PublicId = @PublicId AND IsDeleted = 0";

            return await connection.ExecuteAsync(sql, new { PublicId = publicId }) > 0;
        }

        public async Task<bool> HardDeleteUserAsync(Guid publicId)
        {
            var connection = await GetOpenConnectionAsync();
            const string sql = "DELETE FROM [Identity].[Users] WHERE PublicId = @PublicId";
            return await connection.ExecuteAsync(sql, new { PublicId = publicId }) > 0;
        }

        public async Task<bool> VerifyEmailAsync(Guid publicId)
        {
            var connection = await GetOpenConnectionAsync();
            const string sql = @"
                UPDATE [Identity].[Users] 
                SET IsEmailVerified = 1
                WHERE PublicId = @PublicId";

            return await connection.ExecuteAsync(sql, new { PublicId = publicId }) > 0;
        }

        private async Task<IDbConnection> GetOpenConnectionAsync()
        {
            var connection = _context.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await ((SqlConnection)connection).OpenAsync();

            return connection;
        }

        #endregion
    }
}
