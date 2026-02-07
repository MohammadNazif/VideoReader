using System.Diagnostics;

namespace VideoReader.Utils
{
    public static class VideoChunker
    {
        public static int Split(
            string inputVideoPath,
            string outputFolder,
            int chunkDurationSeconds = 10,
            int overlapSeconds = 1)
        {
            Directory.CreateDirectory(outputFolder);

            // Get video duration
            double duration = GetVideoDuration(inputVideoPath);
            int chunkIndex = 0;

            for (double start = 0; start < duration; start += (chunkDurationSeconds - overlapSeconds))
            {
                string chunkPath = Path.Combine(outputFolder, $"{chunkIndex}.part");

                string args =
                    $"-y -ss {start} -i \"{inputVideoPath}\" " +
                    $"-t {chunkDurationSeconds} " +
                    $"-c copy \"{chunkPath}\"";

                RunFFmpeg(args);
                chunkIndex++;
            }

            return chunkIndex;
        }

        private static double GetVideoDuration(string path)
        {
            string args = $"-i \"{path}\"";

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ffmpeg",
                    Arguments = args,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            string output = process.StandardError.ReadToEnd();
            process.WaitForExit();

            // Parse duration from FFmpeg output
            var durationLine = output.Split('\n')
                .FirstOrDefault(l => l.Contains("Duration"));

            if (durationLine == null)
                throw new Exception("Unable to read video duration");

            var time = durationLine
                .Split("Duration:")[1]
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
