namespace ResumeAnalyzer.Domain.Entities;

public class ResumeAnalysis
{
    public int Id { get; set; }

    public string CandidateName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string ResumeFileName { get; set; } = string.Empty;

    public string ResumeText { get; set; } = string.Empty;

    public int ATSScore { get; set; }

    public string MissingSkills { get; set; } = string.Empty;

    public string Strengths { get; set; } = string.Empty;

    public string Weaknesses { get; set; } = string.Empty;

    public string Suggestions { get; set; } = string.Empty;

    public string InterviewQuestions { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}