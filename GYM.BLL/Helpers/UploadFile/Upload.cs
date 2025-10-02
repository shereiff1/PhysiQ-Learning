using Microsoft.AspNetCore.Http;

namespace GYM.BLL.Helpers.UploadFile
{
    public class Upload
    {
        public static async Task<string> UploadFileAsync(string FolderName, IFormFile File)
        {
            try
            {
                // 1) Get Directory
                string FolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", FolderName);

                // Create directory if it doesn't exist
                if (!Directory.Exists(FolderPath))
                {
                    Directory.CreateDirectory(FolderPath);
                }

                // 2) Get File Name with extension preserved
                string FileName = Guid.NewGuid() + Path.GetExtension(File.FileName);

                // 3) Merge Path with File Name
                string FinalPath = Path.Combine(FolderPath, FileName);

                // 4) Save File As Streams "Data Overtime" - Made Async
                using (var Stream = new FileStream(FinalPath, FileMode.Create))
                {
                    await File.CopyToAsync(Stream);
                }

                return FileName;
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        // Keep the original synchronous method for backward compatibility
        public static string UploadFile(string FolderName, IFormFile File)
        {
            try
            {
                // 1) Get Directory
                string FolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", FolderName);

                // Create directory if it doesn't exist
                if (!Directory.Exists(FolderPath))
                {
                    Directory.CreateDirectory(FolderPath);
                }

                // 2) Get File Name with extension preserved
                string FileName = Guid.NewGuid() + Path.GetExtension(File.FileName);

                // 3) Merge Path with File Name
                string FinalPath = Path.Combine(FolderPath, FileName);

                // 4) Save File As Streams "Data Overtime"
                using (var Stream = new FileStream(FinalPath, FileMode.Create))
                {
                    File.CopyTo(Stream);
                }

                return FileName;
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public static string RemoveFile(string FolderName, string fileName)
        {
            try
            {
                var directory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", FolderName, fileName);

                if (File.Exists(directory))
                {
                    File.Delete(directory);
                    return "File Deleted";
                }

                return "File Not Found";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }
}