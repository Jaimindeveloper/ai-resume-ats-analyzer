namespace ResumeService.Models
{
    public class Resume
    {
        public Guid Id { get; set; }

        public string CandidateName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string ResumeFilePath { get; set; } = string.Empty;

        public string ExtractedText { get; set; } = string.Empty;

        public int ATSScore { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
