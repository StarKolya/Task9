namespace Task9.DTOs;

public class SubmissionDto
{
    public int IdSubmission { get; set; }
    public string StudentFullName { get; set; } = null!;
    public string AssignmentTitle { get; set; } = null!;
    public string RepositoryUrl { get; set; } = null!;
    public string Status { get; set; } = null!;
    public decimal? Score { get; set; }
    public string? Feedback { get; set; }
    public DateTime SubmittedAt { get; set; }
}

public class CreateSubmissionDto
{
    public int AssignmentId { get; set; }
    public int StudentId { get; set; }
    public string RepositoryUrl { get; set; } = null!;
}

public class GradeSubmissionDto
{
    public decimal Score { get; set; }
    public string? Feedback { get; set; }
}
