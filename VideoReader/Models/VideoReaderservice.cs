using System.Collections.Concurrent;

namespace VideoReader.Models
{
    public class QueueService
    {
        private readonly ConcurrentQueue<VideoModel> _queue = new();

        public void Enqueue(VideoModel video)
        {
            _queue.Enqueue(video);
        }

        public VideoModel? Dequeue()
        {
            _queue.TryDequeue(out var video);
            return video;
        }
    }
}
