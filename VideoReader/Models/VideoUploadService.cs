using VideoReader.Storage;
using VideoReader.Utils;

namespace VideoReader.Models
{
    public class VideoUploadService
    {
        private readonly FileStorageService _storage;
        private readonly ChunkQueueService _chunkQueue;

        public VideoUploadService(
            FileStorageService storage,
            ChunkQueueService chunkQueue)
        {
            _storage = storage;
            _chunkQueue = chunkQueue;
        }

        public async Task UploadFullVideoAsync(Guid videoId, IFormFile video)
        {
            // 1️⃣ Save full video
            var fullPath = await _storage.SaveFullVideoAsync(videoId, video);
            var folder = _storage.GetVideoFolder(videoId);

            // 2️⃣ Start LIVE chunking (non-blocking pipeline)
            _ = Task.Run(() =>
            {
                VideoChunker.SplitLive(
                    fullPath,
                    folder,
                    chunk =>
                    {
                        // 3️⃣ Enqueue EACH chunk immediately
                        _chunkQueue.Enqueue(chunk);
                    },
                    chunkDuration: 10
                );
            });
        }
    }
}
