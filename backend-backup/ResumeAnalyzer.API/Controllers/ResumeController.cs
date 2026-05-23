using Microsoft.AspNetCore.Mvc;
using ResumeAnalyzer.Domain.Entities;
using ResumeAnalyzer.Infrastructure.AI;
using ResumeAnalyzer.Infrastructure.Data;
using ResumeAnalyzer.API.Services;

namespace ResumeAnalyzer.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResumeController : ControllerBase
{
    private readonly PdfService _pdfService;
    private readonly GeminiService _geminiService;
    private readonly ApplicationDbContext _context;

    public ResumeController(
        PdfService pdfService,
        GeminiService geminiService,
        ApplicationDbContext context)
    {
        _pdfService = pdfService;
        _geminiService = geminiService;
        _context = context;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadResume(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("Invalid file");
        }

        var resumeText = _pdfService.ExtractText(file);

        var aiResponse = await _geminiService.AnalyzeResume(resumeText);

        var analysis = new ResumeAnalysis
        {
            ResumeFileName = file.FileName,
            ResumeText = resumeText,
            Suggestions = aiResponse
        };

        _context.ResumeAnalyses.Add(analysis);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            ResumeText = resumeText,
            AIResponse = aiResponse
        });
    }

    [HttpGet("history")]
    public IActionResult GetHistory()
    {
        var data = _context.ResumeAnalyses
            .OrderByDescending(x => x.CreatedDate)
            .ToList();

        return Ok(data);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var data = _context.ResumeAnalyses
            .FirstOrDefault(x => x.Id == id);

        if (data == null)
        {
            return NotFound();
        }

        return Ok(data);
    }
}