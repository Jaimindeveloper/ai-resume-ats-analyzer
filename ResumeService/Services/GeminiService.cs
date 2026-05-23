using System.Text;
using System.Text.Json;

namespace ResumeService.Services
{
    public class GeminiService
    {
        private readonly IConfiguration _configuration;

        public GeminiService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string> AnalyzeResume(string resumeText)
        {
            var apiKey = _configuration["Gemini:ApiKey"];

            using var httpClient = new HttpClient();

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
                            text = $"""
                            Analyze this resume for ATS score.
                            Return:
                            1. ATS Score
                            2. Missing Skills
                            3. Improvements
                            4. Summary

                            Resume:
                            {resumeText}
                            """
                        }
                    }
                }
            }
            };

            var json = JsonSerializer.Serialize(requestBody);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await httpClient.PostAsync(
                $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={apiKey}",
                content);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
    }
}
