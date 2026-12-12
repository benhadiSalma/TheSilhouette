namespace TheSilhouette.Services
{
    public class ClothingImageService
    {
        private readonly string _folder;
        private readonly ILogger<ClothingImageService> _logger;

        private const long MaxFileSize = 5 * 1024 * 1024;

        public ClothingImageService(
            IWebHostEnvironment environment,
            ILogger<ClothingImageService> logger)
        {
            _folder = Path.Combine(
                environment.ContentRootPath,
                "App_Data",
                "ClothingImages");

            _logger = logger;
        }

        // Controleert en bewaart een geüploade afbeelding.
        public async Task<string> SaveAsync(IFormFile image)
        {
            if (image.Length <= 0 ||
                image.Length > MaxFileSize)
            {
                throw new InvalidDataException(
                    "De afbeelding mag maximaal 5 MB groot zijn.");
            }

            var extension = Path.GetExtension(image.FileName)
                .ToLowerInvariant();

            if (extension is not (".jpg" or ".jpeg" or ".png"))
            {
                throw new InvalidDataException(
                    "Enkel JPG, JPEG en PNG zijn toegestaan.");
            }

            using var memory = new MemoryStream();

            await image.CopyToAsync(memory);

            var bytes = memory.ToArray();

            if (bytes.Length > MaxFileSize)
            {
                throw new InvalidDataException(
                    "De afbeelding is te groot.");
            }

            // Controleert de bestandssignatuur.
            bool isJpeg = bytes.Length >= 3 &&
                bytes[0] == 0xFF &&
                bytes[1] == 0xD8 &&
                bytes[2] == 0xFF;

            byte[] pngSignature =
            {
                137, 80, 78, 71, 13, 10, 26, 10
            };

            bool isPng = bytes.Length >= 8 &&
                bytes.Take(8).SequenceEqual(pngSignature);

            if ((extension == ".png" && !isPng) ||
                (extension != ".png" && !isJpeg))
            {
                throw new InvalidDataException(
                    "Het bestand is geen geldige afbeelding.");
            }

            Directory.CreateDirectory(_folder);

            // Gebruikt nooit de originele bestandsnaam.
            string fileName =
                Guid.NewGuid().ToString("N") +
                (isPng ? ".png" : ".jpg");

            string path = Path.Combine(_folder, fileName);

            try
            {
                await File.WriteAllBytesAsync(path, bytes);
                return fileName;
            }
            catch
            {
                Delete(fileName);
                throw;
            }
        }

        // Geeft enkel veilige, interne bestandspaden terug.
        public string? GetPath(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName) ||
                Path.GetFileName(fileName) != fileName)
            {
                return null;
            }

            var extension = Path.GetExtension(fileName);

            if (extension is not (".jpg" or ".png"))
            {
                return null;
            }

            if (!Guid.TryParseExact(
                Path.GetFileNameWithoutExtension(fileName),
                "N", out _))
            {
                return null;
            }

            string path = Path.Combine(_folder, fileName);

            return File.Exists(path) ? path : null;
        }

        // Verwijdert een afbeelding indien deze bestaat.
        public void Delete(string? fileName)
        {
            var path = GetPath(fileName);

            if (path == null)
            {
                return;
            }

            try
            {
                File.Delete(path);
            }
            catch (Exception ex)
                when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogWarning(
                    ex, "De afbeelding kon niet worden verwijderd.");
            }
        }
    }
}