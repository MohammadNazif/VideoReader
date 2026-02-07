using Microsoft.AspNetCore.Mvc;
using VideoReader.Models;

namespace VideoReader.Controllers
{
    [ApiController]
    [Route("api/video")]
    public class VideoController : ControllerBase
    {
        private readonly VideoUploadService _service;

        public VideoController(VideoUploadService service)
        {
            _service = service;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile video)
        {
            if (video == null || video.Length == 0)
                return BadRequest("Invalid video");

            var videoId = Guid.NewGuid();
            await _service.UploadFullVideoAsync(videoId, video);

            return Ok(new
            {
                videoId,
                status = "Uploaded & Processing Started"
            });
        }
    }
}
