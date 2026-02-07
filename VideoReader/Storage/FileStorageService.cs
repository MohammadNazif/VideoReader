namespace VideoReader.Storage
{
    public class FileStorageService
    {
        private readonly string _basePath = "UploadedVideos";

        public FileStorageService()
        {
            Directory.CreateDirectory(_basePath);
        }

        public async Task<string> SaveFullVideoAsync(Guid videoId, IFormFile video)
        {
            var folder = Path.Combine(_basePath, videoId.ToString());
            Directory.CreateDirectory(folder);

            var fullPath = Path.Combine(folder, "full.mp4");

            using var fs = new FileStream(fullPath, FileMode.Create);
            await video.CopyToAsync(fs);

            return fullPath;
        }

        public string GetVideoFolder(Guid videoId)
        {
            return Path.Combine(_basePath, videoId.ToString());
        }
    }
}
