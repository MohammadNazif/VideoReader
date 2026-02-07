using System.Diagnostics;
using VideoReader.Models;

namespace VideoReader.Utils
{
    public static class VideoChunker
    {
        public static void SplitLive(
            string inputVideoPath,
            string outputFolder,
            Action<VideoChunk> onChunkReady,
            int chunkDuration = 10)
        {
            Directory.CreateDirectory(outputFolder);

            double duration = GetVideoDuration(inputVideoPath);
            int chunkIndex = 0;

            for (double start = 0; start < duration; start += chunkDuration)
            {
                string chunkPath = Path.Combine(
                    outputFolder,
                    $"{chunkIndex}.ts"   // IMPORTANT: playable format
                );

                string args =
                    $"-y -ss {start} -i \"{inputVideoPath}\" " +
                    $"-t {chunkDuration} -c copy \"{chunkPath}\"";

                RunFFmpeg(args);

                // 🔥 Notify system immediately
                onChunkReady(new VideoChunk
                {
                    ChunkIndex = chunkIndex,
                    FilePath = chunkPath
                });

                chunkIndex++;
            }
        }

        // ----------------- helpers -----------------

        private static double GetVideoDuration(string path)
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ffmpeg",
                    Arguments = $"-i \"{path}\"",
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            var output = process.StandardError.ReadToEnd();
            process.WaitForExit();

            var line = output.Split('\n')
                             .First(l => l.Contains("Duration"));

            var time = line.Split("Duration:")[1]
                           .Split(",")[0]
                           .Trim();

            return TimeSpan.Parse(time).TotalSeconds;
        }

        private static void RunFFmpeg(string arguments)
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ffmpeg",
                    Arguments = arguments,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                string error = process.StandardError.ReadToEnd();
                throw new Exception($"FFmpeg failed: {error}");
            }
        }
    }
}
