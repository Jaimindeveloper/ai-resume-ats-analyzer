using System.Text;
using System.Text.Json;
using ResumeAnalyzer.Application.DTOs;
using Microsoft.Extensions.Configuration;

namespace ResumeAnalyzer.Infrastructure.AI;

public class GeminiService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GeminiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Gemini:ApiKey"]!;
    }

    public async Task<string> AnalyzeResume(string resumeText)
    {
        var prompt = $@"
Analyze this resume and return valid JSON only.

Return:
- ATSScore
- MissingSkills
- Strengths
- Weaknesses
- Suggestions
- InterviewQuestions

Resume:
{resumeText}";

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new
                        {
                            text = prompt
                        }
                    }
                }
            }
        };

        var json = JsonSerializer.Serialize(requestBody);

        var response = await _httpClient.PostAsync(
            $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={_apiKey}",
            new StringContent(json, Encoding.UTF8, "application/json"));

        return await response.Content.ReadAsStringAsync();
    }
}