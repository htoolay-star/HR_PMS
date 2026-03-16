using HR_PMS.Domain.Interfaces;
using HR_PMS.Shared.Constants;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_PMS.Domain.Services
{
    public class FileService(IWebHostEnvironment environment) : IFileService
    {
        public async Task<string> SaveFileAsync(IFormFile file, string[] allowedExtensions)
        {
            if (file == null || file.Length == 0)
                throw new Exception(AuthMessages.Files.FileEmpty);

            if (file.Length > AuthConstants.Files.MaxImageSize)
                throw new Exception(AuthMessages.Files.FileSizeExceeded);

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                throw new Exception(string.Format(AuthMessages.Files.InvalidFileType, string.Join(", ", allowedExtensions)));
            }

            string folderPath = Path.Combine(environment.WebRootPath, AuthConstants.Files.ProfileUploadFolder);
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string uniqueFileName = $"{Guid.NewGuid()}{extension}";
            string fullPath = Path.Combine(folderPath, uniqueFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/{AuthConstants.Files.ProfileUploadFolder}/{uniqueFileName}";
        }

        public void DeleteFile(string? relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return;

            var absolutePath = Path.Combine(environment.WebRootPath, relativePath.TrimStart('/'));

            if (File.Exists(absolutePath))
            {
                File.Delete(absolutePath);
            }
        }
    }
}
