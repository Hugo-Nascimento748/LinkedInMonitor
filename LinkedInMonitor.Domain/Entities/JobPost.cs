namespace LinkedInMonitor.Domain.Entities;

public class JobPost
{
    public string Id { get; set; } = string.Empty; // ID único do post ou URL
    public string Title { get; set; } = string.Empty;
    public string Snippet { get; set; } = string.Empty; // Resumo do post
    public string Link { get; set; } = string.Empty;
    public DateTime FoundAt { get; set; } = DateTime.UtcNow;
}