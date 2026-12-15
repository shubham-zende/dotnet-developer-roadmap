namespace EmployeeManagement.Services
{
    /// <summary>
    /// Server-side checks for an uploaded profile photo. Kept separate (and static)
    /// so it is easy to unit test without any file system.
    /// </summary>
    public static class PhotoValidator
    {
        public const long MaxFileSizeInBytes = 2 * 1024 * 1024; // 2 MB

        public static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

        // "Magic numbers": the first bytes every real JPG/PNG file starts with.
        // Checking them stops someone renaming virus.exe to virus.jpg.
        private static readonly byte[] JpegSignature = { 0xFF, 0xD8, 0xFF };
        private static readonly byte[] PngSignature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

        /// <summary>Returns an error message, or null when the file is valid.</summary>
        public static string? Validate(IFormFile file)
        {
            if (file.Length == 0)
            {
                return "The selected photo is empty.";
            }

            if (file.Length > MaxFileSizeInBytes)
            {
                return "Photo must be 2 MB or smaller.";
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                return "Only JPG, JPEG and PNG files are allowed.";
            }

            if (!HasValidSignature(file, extension))
            {
                return "The file content is not a valid JPG or PNG image.";
            }

            return null;
        }

        private static bool HasValidSignature(IFormFile file, string extension)
        {
            var expected = extension == ".png" ? PngSignature : JpegSignature;
            var header = new byte[expected.Length];

            using var stream = file.OpenReadStream();
            int read = stream.Read(header, 0, header.Length);

            return read == expected.Length && header.SequenceEqual(expected);
        }
    }
}
