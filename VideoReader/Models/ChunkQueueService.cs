using System.Collections.Concurrent;

namespace VideoReader.Models
{
    public class ChunkQueueService
    {
        private readonly ConcurrentQueue<VideoChunk> _queue = new();

        public void Enqueue(VideoChunk chunk)
            => _queue.Enqueue(chunk);

        public bool TryDequeue(out VideoChunk chunk)
            => _queue.TryDequeue(out chunk);
    }
}
