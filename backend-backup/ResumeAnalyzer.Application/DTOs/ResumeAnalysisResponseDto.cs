namespace ResumeAnalyzer.Application.DTOs;

public class ResumeAnalysisResponseDto
{
    public int ATSScore { get; set; }

    public List<string> MissingSkills { get; set; } = new();

    public List<string> Strengths { get; set; } = new();

    public List<string> Weaknesses { get; set; } = new();

    public List<string> Suggestions { get; set; } = new();

    public List<string> InterviewQuestions { get; set; } = new();
}