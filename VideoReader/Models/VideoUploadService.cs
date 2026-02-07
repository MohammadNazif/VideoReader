
using VideoReader.Storage;
using VideoReader.Utils;


namespace VideoReader.Models
{
    public class VideoUploadService
    {
        private readonly FileStorageService _storage;
        private readonly QueueService _queue;

        public VideoUploadService(
            FileStorageService storage,
            QueueService queue)
        {
            _storage = storage;
            _queue = queue;
        }

        public async Task UploadFullVideoAsync(Guid videoId, IFormFile video)
        {
            // Save full video
            var fullPath = await _storage.SaveFullVideoAsync(videoId, video);

            var folder = _storage.GetVideoFolder(videoId);

            // Create chunks internally
            int totalChunks = VideoChunker.Split(
    fullPath,
    folder,
    chunkDurationSeconds: 10,
    overlapSeconds: 1
); ;

            var model = new VideoModel
            {
                Id = videoId,
                TotalChunks = totalChunks,
                CreatedAt = DateTime.UtcNow
            };

            // Enqueue for background processing
            _queue.Enqueue(model);
        }
    }
}
