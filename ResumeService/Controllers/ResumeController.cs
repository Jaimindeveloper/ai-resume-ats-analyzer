using Microsoft.AspNetCore.Mvc;
using ResumeService.Services;

namespace ResumeService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResumeController : ControllerBase
    {
        private readonly GeminiService _geminiService;

        public ResumeController(GeminiService geminiService)
        {
            _geminiService = geminiService;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> AnalyzeResume(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            using var reader = new StreamReader(file.OpenReadStream());

            var text = await reader.ReadToEndAsync();

            var result = await _geminiService.AnalyzeResume(text);

            return Ok(result);
        }
    }
}
