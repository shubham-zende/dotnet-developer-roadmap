namespace EmployeeManagement.Services
{
    public interface IPhotoService
    {
        /// <summary>Returns an error message, or null when the file is valid.</summary>
        string? Validate(IFormFile file);

        /// <summary>Saves the file and returns the generated file name to store in the database.</summary>
        Task<string> SaveAsync(IFormFile file);

        void Delete(string? fileName);

        /// <summary>Full path of a stored photo, or null if it does not exist.</summary>
        string? GetFullPath(string fileName);

        string GetContentType(string fileName);
    }
}
