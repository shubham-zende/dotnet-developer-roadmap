namespace EmployeeManagement.Services
{
    /// <summary>
    /// Stores profile photos on disk.
    /// Security decisions:
    ///  - Folder is OUTSIDE wwwroot (App_Data/EmployeePhotos), so files can't be opened
    ///    directly by URL; they are served only through EmployeeController.Photo.
    ///  - The original file name is never used; we generate a GUID name, so there are
    ///    no collisions and no path tricks like "../../web.config".
    ///  - Only the file name is stored in the database, not the whole path.
    /// </summary>
    public class PhotoService : IPhotoService
    {
        private readonly string _folder;
        private readonly ILogger<PhotoService> _logger;

        public PhotoService(IWebHostEnvironment env, IConfiguration config, ILogger<PhotoService> logger)
        {
            _logger = logger;
            var relativeFolder = config["PhotoStorage:Folder"] ?? "App_Data/EmployeePhotos";
            _folder = Path.Combine(env.ContentRootPath, relativeFolder);
            Directory.CreateDirectory(_folder);
        }

        public string? Validate(IFormFile file) => PhotoValidator.Validate(file);

        public async Task<string> SaveAsync(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(_folder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.CreateNew))
            {
                await file.CopyToAsync(stream);
            }

            _logger.LogInformation("Saved employee photo {FileName}", fileName);
            return fileName;
        }

        public void Delete(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }

            try
            {
                var fullPath = GetFullPath(fileName);
                if (fullPath != null)
                {
                    File.Delete(fullPath);
                }
            }
            catch (Exception ex)
            {
                // A leftover file is not worth failing the user's request for; just log it.
                _logger.LogWarning(ex, "Could not delete photo {FileName}", fileName);
            }
        }

        public string? GetFullPath(string fileName)
        {
            // Path.GetFileName strips any folder part, so "../x" can't escape our folder.
            var fullPath = Path.Combine(_folder, Path.GetFileName(fileName));
            return File.Exists(fullPath) ? fullPath : null;
        }

        public string GetContentType(string fileName)
        {
            return Path.GetExtension(fileName).ToLowerInvariant() == ".png" ? "image/png" : "image/jpeg";
        }
    }
}
