using Microsoft.AspNetCore.Http;

namespace Demo.BusinessLogic.Services.AttachmentService
{
    public class AttachmentService : IAttachmentService
    {
        List<string> allowedExtensions = [".png", ".jpg", ".jpeg"];
        // 2MB => 2 * 1024 * 1024 = 2097152
        const int maxSize = 2_097_152;

        public string? Upload(IFormFile file, string folderName)
        {
            // 1 - Check Extension
            var extension = Path.GetExtension(file.FileName);
            if (!allowedExtensions.Contains(extension)) return null;
            // 2 - Check Size
            if (file.Length > maxSize || file.Length == 0) return null;
            // 3 - Get Located Path
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", folderName);
            // 4 - Make attachment name unique
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            // 5 - Get FilePath
            var filePath = Path.Combine(folderPath, fileName);
            // 6 - Create file stream
            using FileStream fs = new FileStream(filePath, FileMode.Create);
            /*
             FileMode.CreateNew => creates a new file. If the file already exists, an IOException is thrown.
             FileMode.Create => creates a new file. If the file already exists, it will be overwritten.
             FileMode.Open => opens an existing file. If the file does not exist, a FileNotFoundException is thrown.    
             FileMode.Append => opens an existing file and seeks to the end of the file, or creates a new file. This requires FileIOPermissionAccess.Append permission.
             FileMode.Truncate => opens an existing file and truncates its size to zero bytes. The file must exist.
             FileMode.OpenOrCreate => opens a file if it exists; otherwise, a new file is created.
             */
            // 7 - Use stream to copy file
            file.CopyTo(fs);
            // 8 - Return fileName to store in database
            return fileName;
        }

        public bool Delete(string filePath)
        {
            if(File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }
            return false;
        }

    }
}
