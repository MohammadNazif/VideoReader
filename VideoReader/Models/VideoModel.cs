namespace VideoReader.Models
{
   
  public class VideoModel
    {
        public Guid Id { get; set; }
        public int TotalChunks { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = "Queued";

        private int _processedChunks;
        public int ProcessedChunks => _processedChunks;

        public void IncrementProcessedChunks()
            => Interlocked.Increment(ref _processedChunks);
    }

    public class VideoChunk
    {
        public Guid VideoId { get; set; }
        public int ChunkIndex { get; set; }
        public string FilePath { get; set; }
    }
}
