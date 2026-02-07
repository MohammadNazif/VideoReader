using System.Diagnostics;

namespace VideoReader
{
    public class VideoService
    {
        
            public async Task ProcessVideoAsync(string videoPath)
            {
                // Step 1: Extract audio
                await ExtractAudioAsync(videoPath);

                // Step 2: (Later) Transcribe
                // Step 3: (Later) Generate notes
            }

            private async Task ExtractAudioAsync(string videoPath)
            {
                var audioPath = Path.ChangeExtension(videoPath, ".wav");

                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "ffmpeg",
                        Arguments = $"-i \"{videoPath}\" \"{audioPath}\"",
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };

                process.Start();
                await process.WaitForExitAsync();
            }
        }

    }

