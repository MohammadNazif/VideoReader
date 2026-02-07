using VideoReader.Models;
using VideoReader.Storage;

public class VideoProcessingWorker : BackgroundService
{
    private readonly QueueService _queue;
    private readonly FileStorageService _storage;

    private const int MAX_PARALLEL_CHUNKS = 3;

    public VideoProcessingWorker(
        QueueService queue,
        FileStorageService storage)
    {
        _queue = queue;
        _storage = storage;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var video = _queue.Dequeue();
            if (video == null)
            {
                await Task.Delay(500, stoppingToken);
                continue;
            }

            video.Status = "Processing";
            Console.WriteLine($"[VIDEO] {video.Id} started");

            var folder = _storage.GetVideoFolder(video.Id);
            var chunks = Directory.GetFiles(folder, "*.part").OrderBy(f => f);

            var semaphore = new SemaphoreSlim(MAX_PARALLEL_CHUNKS);
            var tasks = chunks.Select(chunk =>
                ProcessChunkWithSemaphore(video, chunk, semaphore, stoppingToken));

            await Task.WhenAll(tasks);

            video.Status = "Completed";
            Console.WriteLine($"[VIDEO] {video.Id} completed");
        }
    }

    private async Task ProcessChunkWithSemaphore(
        VideoModel video,
        string chunkPath,
        SemaphoreSlim semaphore,
        CancellationToken token)
    {
        await semaphore.WaitAsync(token);
        try
        {
            await ProcessChunkAsync(video, chunkPath);
        }
        finally
        {
            semaphore.Release();
        }
    }

    private async Task ProcessChunkAsync(VideoModel video, string chunkPath)
    {
        var name = Path.GetFileName(chunkPath);
        Console.WriteLine($"[CHUNK] {name} processing");

        await Task.Delay(400); // simulate work

        var transcriptPath = chunkPath + ".txt";
        await File.WriteAllTextAsync(transcriptPath, $"Transcript for {name}");

        video.IncrementProcessedChunks();
        Console.WriteLine($"[CHUNK] {name} done ({video.ProcessedChunks}/{video.TotalChunks})");
    }
}
