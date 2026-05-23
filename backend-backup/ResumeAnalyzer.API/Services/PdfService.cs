using Microsoft.AspNetCore.Http;
using UglyToad.PdfPig;

namespace ResumeAnalyzer.API.Services;

public class PdfService
{
    public string ExtractText(IFormFile file)
    {
        using var stream = file.OpenReadStream();

        using var pdf = PdfDocument.Open(stream);

        string text = "";

        foreach (var page in pdf.GetPages())
        {
            text += page.Text;
        }

        return text;
    }
}