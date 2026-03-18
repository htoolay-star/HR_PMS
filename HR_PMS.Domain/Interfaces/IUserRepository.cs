using HR_PMS.Domain.Entities;
using HR_PMS.Shared.DTOs.AuthDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByPublicIdAsync(Guid publicId);
        Task<User?> GetByRefreshTokenAsync(string refreshToken);
        Task AddAsync(User user);
        Task<bool> ExistsAsync(string email);
        Task<User?> GetByEmailAsync(string email);
        Task<IEnumerable<string>> GetUserRolesAsync(int userId);
        Task<Guid?> CreateUserWithSpAsync(User user, byte defaultRoleId);
        Task<bool> PatchUserAsync(Guid publicId, UpdateUserRequest request);
        Task<bool> UpdatePasswordHashAsync(Guid publicId, string newHash);
        Task<bool> UpdateEmailAsync(Guid publicId, string newEmail);
        Task<bool> UpdateProfilePictureAsync(Guid publicId, string? imageUrl);
        Task<bool> SoftDeleteUserAsync(Guid publicId);
        Task<bool> HardDeleteUserAsync(Guid publicId);
        Task<bool> VerifyEmailAsync(Guid publicId);
    }
}
